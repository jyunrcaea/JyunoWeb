using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jyuno;
using Jyuno.Execution;

namespace JyunoNext;

/// <summary>
/// 웹 워커 안에서 Jyuno 2.0 프리뷰 스크립트를 컴파일하고 실행합니다. (2.0 플레이그라운드의 엔진)
/// 실행 방식은 Interpret, JIT와, 스크립트를 JavaScript로 바꾸는 Native JS입니다. (Native JS의 실행은 워커의 JS 엔진이 함)
/// </summary>
[SupportedOSPlatform("browser")]
public static partial class NextSandbox
{
    /// <summary>워커의 메시지 채널로 출력 조각을 보냅니다. (kind: out, input, notice)</summary>
    [JSImport("globalThis.jyunoHost.post")]
    private static partial void Post(string kind , string text);

    /// <summary>스크립트 파일 이름 (오류 메시지에 보임)</summary>
    public const string FileName = "main.uno";

    /// <summary>문자열 길이와 컬렉션 원소 수의 상한. 기본값(2^26)은 브라우저 탭에는 너무 커서 줄임</summary>
    const int MaxSize = 1 << 23;

    static NextSandbox()
    {
        // Runtime의 In 기본값은 System.Console.In인데, 브라우저의 .NET에서는 Console.In을 읽으면 PlatformNotSupportedException이 남.
        // (2.0 프리뷰의 new Runtime()이 그대로 실패함, preview.8에서도 같음) 미리 다른 리더를 넣어두면 Console.In은 그 리더를 돌려줌
#pragma warning disable CA1416 // 브라우저에서도 SetIn은 동작함 (읽기만 지원하지 않음)
        Console.SetIn(TextReader.Null);
#pragma warning restore CA1416
    }

    /// <summary>워커가 준비되었는지 확인 (Jyuno 버전과 .NET 버전을 알려줌)</summary>
    [JSExport]
    public static string Ping() => $"{JyunoVersion} on .NET {Environment.Version}";

    static string JyunoVersion =>
        typeof(Runtime).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion.Split('+')[0]
        ?? typeof(Runtime).Assembly.GetName().Version?.ToString(3) ?? "?";

    /// <summary>스크립트를 Interpret나 JIT로 컴파일하고 실행해서, 결과를 JSON으로 돌려줍니다.</summary>
    [JSExport]
    public static string Run(string code , string stdin , string optionsJson)
    {
        var options = JsonSerializer.Deserialize(optionsJson , NextJsonContext.Default.NextOptions) ?? new NextOptions();
        var output = new OutputWriter(Post);
        var input = new EchoReader(stdin.Replace("\r\n" , "\n") , output);
        var result = new NextResult { Engine = options.Mode == "jit" ? "jit" : "interpret" };
        Runtime runtime = CreateRuntime(options , output , input);

        var stopwatch = Stopwatch.StartNew();
        Script script;
        try
        {
            script = runtime.Compile(Normalize(code) , FileName , options.Mode == "jit" ? ExecutionMode.Jit : ExecutionMode.Interpret);
        }
        catch (JyunoCompileException e)
        {
            result.CompileMs = stopwatch.Elapsed.TotalMilliseconds;
            SetCompileErrors(result , e);
            return Serialize(result);
        }
        result.CompileMs = stopwatch.Elapsed.TotalMilliseconds;

        stopwatch.Restart();
        try
        {
            object? value = script.Run();
            result.Status = "ok";
            if (value is not null)
            {
                result.Value = Values.Show(value);
                result.ValueType = TypeName(value.GetType());
            }
        }
        catch (Exception e)
        {
            SetRunError(result , e);
        }
        result.ElapsedMs = stopwatch.Elapsed.TotalMilliseconds;
        output.Flush();
        result.InputExhausted = input.Exhausted;
        return Serialize(result);
    }

    /// <summary>Native JS: 스크립트를 JavaScript로 바꿉니다. 실행은 워커가 합니다.</summary>
    [JSExport]
    public static string CompileJs(string code , string optionsJson)
    {
        var options = JsonSerializer.Deserialize(optionsJson , NextJsonContext.Default.NextOptions) ?? new NextOptions();
        var result = new NextResult { Engine = "native-js" };
        Runtime runtime = CreateRuntime(options , TextWriter.Null , TextReader.Null);
        var stopwatch = Stopwatch.StartNew();
        try
        {
            result.Code = runtime.GenerateJavaScript(Normalize(code) , FileName , new JavaScriptOptions { GlobalName = "JyunoProgram" , Node = false });
            result.Status = "ok";
        }
        catch (JyunoCompileException e)
        {
            SetCompileErrors(result , e);
        }
        catch (Exception e)
        {
            SetRunError(result , e);
        }
        result.CompileMs = stopwatch.Elapsed.TotalMilliseconds;
        return Serialize(result);
    }

    static string Normalize(string code) => code.Replace("\r\n" , "\n");

    static Runtime CreateRuntime(NextOptions options , TextWriter output , TextReader input)
    {
        // new Runtime()에는 계산만 하는 라이브러리(String, List, Dictionary, Json, DateTime 계산 등)가 들어 있고,
        // Console, Math, Random, Time은 호스트가 골라서 넣음. 스레드(JyunoLibrary.Thread)는 브라우저에서 만들수 없으므로 넣지 않음
        var runtime = new Runtime {
            Out = output ,
            In = input ,
            MaxStringLength = MaxSize ,
            MaxCollectionCount = MaxSize ,
        };
        runtime.AddLibrary(JyunoLibrary.Console);
        if (options.Math)
            runtime.AddLibrary(JyunoLibrary.Math);
        if (options.Random)
            runtime.AddLibrary(JyunoLibrary.Random);
        if (options.Time)
            runtime.AddLibrary(JyunoLibrary.Time);
        if (options.Host)
            AddHostFunctions(runtime , output);
        return runtime;
    }

    /// <summary>
    /// C# 프로그램이 스크립트에 자기 함수를 넣는 예시. 점이 있는 이름은 네임스페이스(Game)에 들어갑니다.
    /// Native JS에서는 jyuno-next-worker.js의 hostFunctions가 같은 일을 합니다.
    /// </summary>
    static void AddHostFunctions(Runtime runtime , TextWriter output)
    {
        int spawned = 0;
        runtime.AddFunction("Game.Spawn" , (string name , int count) => {
            if (count < 0)
                throw new InvalidOperationException("count는 0 이상이어야 합니다.");
            spawned += count;
            output.WriteLine($"[호스트] {name} {count}마리를 소환했습니다.");
            return spawned;
        });
        runtime.AddFunction("Game.Distance" , (double x , double y) => Math.Sqrt(x * x + y * y) , pure: true);
        runtime.AddConstant("Game.MaxLevel" , 99);
    }

    static void SetCompileErrors(NextResult result , JyunoCompileException e)
    {
        result.Status = "compile";
        result.Errors = e.Errors.Select(d => new NextDiagnostic { Line = d.Line , Column = d.Column , Message = d.Message }).ToList();
        if (e.Errors.Count > 0)
        {
            result.Line = e.Errors[0].Line;
            result.Message = e.Errors[0].Message;
        }
        else
        {
            result.Message = e.Message;
        }
    }

    static void SetRunError(NextResult result , Exception e)
    {
        switch (e)
        {
            case JyunoThrownException:
                result.Status = "throw";
                break;
            case JyunoLimitException:
                result.Status = "limit";
                break;
            case JyunoException:
                result.Status = "error";
                break;
            default:
                // 호스트 함수가 던진 예외는 스크립트가 잡을수 없고, 원래 예외 그대로 실행 밖으로 나옴
                result.Status = "host";
                result.ExceptionType = e.GetType().Name;
                break;
        }
        result.Message = e.Message;
        result.Line = e is JyunoException j ? j.Line : -1;
    }

    static string TypeName(Type type)
    {
        if (type == typeof(long)) return "long";
        if (type == typeof(int)) return "int";
        if (type == typeof(double)) return "double";
        if (type == typeof(string)) return "string";
        if (type == typeof(bool)) return "bool";
        if (type == typeof(char)) return "char";
        if (type.IsGenericType)
        {
            string name = type.Name[..type.Name.IndexOf('`')];
            return $"{name}<{string.Join(", " , type.GetGenericArguments().Select(TypeName))}>";
        }
        return type.Name;
    }

    static string Serialize(NextResult result) => JsonSerializer.Serialize(result , NextJsonContext.Default.NextResult);

    /// <summary>
    /// 출력을 모아서 보냅니다. 반복문에서 한 글자씩 메시지를 보내면 매우 느려지므로 일정 크기나 시간이 지나면 한꺼번에 보냅니다.
    /// 1.x 플레이그라운드(JyunoSandbox.OutputBuffer)와 같은 규칙입니다.
    /// </summary>
    sealed class OutputWriter : TextWriter
    {
        public OutputWriter(Action<string , string> post)
        {
            this.post = post;
            NewLine = "\n";
        }
        readonly Action<string , string> post;
        readonly StringBuilder buffer = new();
        readonly Stopwatch clock = Stopwatch.StartNew();
        long total;
        bool truncated;
        const long MaxOutput = 2_000_000;

        public override Encoding Encoding => Encoding.UTF8;

        public override void Write(char value) => Write(value.ToString());

        public override void Write(char[] buffer , int index , int count) => Write(new string(buffer , index , count));

        public override void Write(string? text)
        {
            if (truncated || string.IsNullOrEmpty(text))
                return;
            total += text.Length;
            if (total > MaxOutput)
            {
                truncated = true;
                Flush();
                post("notice" , "출력이 너무 많아서 2,000,000자 이후로는 표시하지 않습니다.");
                return;
            }
            buffer.Append(text);
            if (buffer.Length > 16_384 || clock.ElapsedMilliseconds > 50)
                Flush();
        }

        public override void WriteLine(string? text)
        {
            Write(text);
            Write("\n");
        }

        public override void WriteLine() => Write("\n");

        public void Echo(string text)
        {
            Flush();
            post("input" , text);
        }

        public override void Flush()
        {
            if (buffer.Length > 0)
            {
                post("out" , buffer.ToString());
                buffer.Clear();
            }
            clock.Restart();
        }
    }

    /// <summary>입력을 한 줄씩 읽고, 읽은 줄을 터미널에도 보여줌. 입력이 끝났는지 기억함</summary>
    sealed class EchoReader : TextReader
    {
        public EchoReader(string text , OutputWriter output)
        {
            reader = new StringReader(text);
            this.output = output;
        }
        readonly StringReader reader;
        readonly OutputWriter output;
        public bool Exhausted { get; private set; }

        public override string? ReadLine()
        {
            string? line = reader.ReadLine();
            if (line is null)
                Exhausted = true;
            else
                output.Echo(line + "\n");
            return line;
        }

        public override int Peek() => reader.Peek();

        public override int Read()
        {
            int c = reader.Read();
            if (c < 0)
                Exhausted = true;
            else
                output.Echo(((char)c).ToString());
            return c;
        }
    }
}

public sealed class NextOptions
{
    /// <summary>"interpret", "jit", "native-js"</summary>
    public string Mode { get; set; } = "interpret";
    public bool Math { get; set; } = true;
    public bool Random { get; set; } = true;
    public bool Time { get; set; } = true;
    /// <summary>이 사이트가 넣는 호스트 함수 (Game.Spawn, Game.Distance, Game.MaxLevel)</summary>
    public bool Host { get; set; } = true;
}

public sealed class NextDiagnostic
{
    public int Line { get; set; }
    public int Column { get; set; }
    public string Message { get; set; } = "";
}

public sealed class NextResult
{
    /// <summary>ok, compile(컴파일 오류), error, throw, limit, host</summary>
    public string Status { get; set; } = "ok";
    public string? Value { get; set; }
    public string? ValueType { get; set; }
    public string? Message { get; set; }
    public string? ExceptionType { get; set; }
    /// <summary>오류가 난 줄 (1부터, 모르면 -1)</summary>
    public int Line { get; set; } = -1;
    public List<NextDiagnostic>? Errors { get; set; }
    public double CompileMs { get; set; }
    public double ElapsedMs { get; set; }
    public bool InputExhausted { get; set; }
    /// <summary>"interpret", "jit", "native-js"</summary>
    public string? Engine { get; set; }
    /// <summary>Native JS로 만든 JavaScript (CompileJs)</summary>
    public string? Code { get; set; }
}

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase , DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
[JsonSerializable(typeof(NextOptions))]
[JsonSerializable(typeof(NextResult))]
public partial class NextJsonContext : JsonSerializerContext;
