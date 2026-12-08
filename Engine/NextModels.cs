using System.Text.Json.Serialization;

namespace JyunoWeb.Engine;

// Jyuno 2.0 프리뷰 엔진(Next/NextSandbox.cs)과 주고받는 값. 엔진은 따로 빌드하므로(다른 Jyuno 버전) 모양만 같게 맞춥니다.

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
    /// <summary>Native JS로 만든 JavaScript (JS 보기)</summary>
    public string? Code { get; set; }
}

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase , DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
[JsonSerializable(typeof(NextOptions))]
[JsonSerializable(typeof(NextResult))]
public partial class NextJsonContext : JsonSerializerContext;

/// <summary>다른 페이지(2.0 소개)에서 "실행해보기"를 눌렀을 때 2.0 플레이그라운드로 넘겨줄 코드</summary>
public sealed class NextPlaygroundState
{
    (string Code, string? Stdin, string? Title)? pending;

    public void Open(string code , string? stdin = null , string? title = null) => pending = (code, stdin, title);

    public (string Code, string? Stdin, string? Title)? Take()
    {
        var value = pending;
        pending = null;
        return value;
    }
}
