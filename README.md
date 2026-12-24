# JyunoWeb

[Jyuno](https://github.com/jyunrcaea/Jyuno)를 소개하고, 브라우저에서 바로 실행해 볼수 있는 플레이그라운드를 제공하는 웹사이트입니다.

**👉 https://jyunrcaea.github.io/JyunoWeb/**

## 페이지
- **소개** (`/`) : Jyuno가 무엇이고 왜 만들었는지
- **문법 가이드** (`/guide`) : 모든 문법과 명령어, 예제마다 "실행해보기" 버튼
- **C#에서 쓰기** (`/csharp`) : Runtime / Interpreter / AddFunction 등 C# 연동 방법
- **플레이그라운드** (`/playground`) : 브라우저 안에서 진짜 Jyuno 인터프리터를 실행
- **Native JS** (`/native-js`) : Jyuno를 JavaScript로 변환하는 Native JS 소개와 연구 결과(성능, 호환성 검증, 제약), 브라우저에서 두 엔진을 직접 비교하는 데모
- **문제 풀기** (`/problems`) : Jyuno로 푸는 온라인 저지. 53문제, 제출하면 브라우저 안에서 채점
- **Jyuno 2.0 프리뷰** (`/next`) : 준비 중인 2.0(`next` 분기)의 소개. 1.x와의 차이, 새 문법, 실행 방식 네 가지와 브라우저 안의 속도 비교, 2.0 C# API, 로드맵
- **2.0 플레이그라운드** (`/next/playground`) : 브라우저 안에서 Jyuno 2.0.0-preview.8을 Interpret, JIT, Native JS로 실행. 예제 20개, 변환된 JavaScript 보기

다른 페이지는 모두 1.x(1.10.1) 기준입니다.

## 문제 추가하기
문제는 [`Engine/Problems.cs`](Engine/Problems.cs)에 있습니다. 지문과 예제 입력, 숨겨진 테스트 입력을 만드는 함수(`Tests`),
C#으로 작성한 풀이(`Solve`)를 적으면 예제 출력과 테스트 정답은 풀이로 자동 계산됩니다.
1001~1043번은 입력이 한 줄에 값 하나이고, 1044번부터는 한 줄에 여러 값을 공백으로 구분해 주기도 합니다. (`div (console.readline) " "`로 나눠 읽음)
채점은 [`Engine/Judge.cs`](Engine/Judge.cs)가 웹 워커 안에서 [`Engine/JyunoHost.cs`](Engine/JyunoHost.cs)의 `RunCase`로 하며,
줄 끝 공백과 마지막 빈 줄은 무시하고 비교합니다.

## 플레이그라운드는 어떻게 동작하나요?
Blazor WebAssembly 앱이 NuGet의 `Jyuno`, `JyunoSdk.NativeJs` 패키지를 그대로 참조합니다.
스크립트는 **웹 워커** 안에 따로 띄운 .NET 런타임에서 실행되므로 ([`wwwroot/js/jyuno-worker.js`](wwwroot/js/jyuno-worker.js), [`Engine/JyunoSandbox.cs`](Engine/JyunoSandbox.cs)),

- 무한 반복문이 있어도 화면이 멈추지 않고, 중지 버튼으로 워커를 종료할수 있습니다.
- `console.*` 명령어는 화면의 터미널로 출력하도록 웹용으로 다시 구현했고, `console.readline`은 입력 칸의 내용을 한 줄씩 읽습니다.
- 샌드박스 설정에서 명령어 묶음(Jyuno 1.9.0의 `JyunoCommandSetup`: Console, Math, DateTime, File)과 `EnableRemoveVariable`, `BlockSubstitute`를 켜고 끌수 있습니다. File 명령어는 브라우저 안의 가상 디스크에서만 동작합니다.
- 날짜와 시간(`datetime`, `timespan`, Jyuno 1.9.0)은 두 엔진 모두에서 켜집니다. 다운로드를 줄이려고 ICU와 시간대 데이터를 받지 않으므로(`InvariantGlobalization`), C# 인터프리터의 지역 시간(`datetime.now`, `tolocal`)은 UTC와 같고, Native JS는 브라우저의 시간대를 씁니다.
- 호스트 함수(`random`, `time.now`, `text.at`, `text.upper`)는 C# 프로그램이 `runtime.AddFunction`으로 함수를 추가하는 예시입니다. ([`Engine/JyunoHost.cs`](Engine/JyunoHost.cs))
  `less`, `greater`, `and`, `or`, `not`, `length`는 Jyuno 1.3.2부터 기본 명령어입니다. 기본 명령어와 같은 이름은 `AddFunction`이 `false`를 반환하고 무시되니 추가하지 마세요.
- 샌드박스 설정의 **Native JS**를 켜면 C# 인터프리터 대신, [JyunoSdk](https://github.com/jyunrcaea/JyunoSdk)의 `JyunoSdk.NativeJs` 패키지로 코드를 JavaScript로 변환해서 워커의 JS 엔진으로 실행합니다. (기본값은 C#)
  변환은 워커의 .NET이(`JyunoSandbox.CompileNativeJs`), 실행과 호스트 함수는 [`jyuno-worker.js`](wwwroot/js/jyuno-worker.js)가 맡습니다.
  반복문과 함수 호출이 많은 코드에서 훨씬 빠르지만, 삭제(`x =`), 내장 함수 재정의, 블록 안으로 들어가는 goto는 쓸수 없습니다. (`ttl`과 `try`/`catch`/`throw`는 JyunoSdk 0.7.0부터, `datetime`과 `timespan`은 0.9.0부터, 함수 값(`@이름`, 클로저, `array.map` 등)은 0.10.0부터 변환)
  File 명령어는 JyunoSdk.NativeJs가 Node.js의 `fs`로 실행하므로, 이 사이트에서는 C# 인터프리터에서만 켭니다.
- 스크립트가 붙잡을수 있는 메모리는 C# 인터프리터(Jyuno 1.7.0의 `Interpreter.MemoryLimit`)와 Native JS(`run({ memoryLimit })`) 모두 256MB로 제한합니다. ([`JyunoHost.MemoryLimit`](Engine/JyunoHost.cs))
  리스트나 문자열이 끝없이 커져도 브라우저 탭이 죽기 전에 Jyuno 오류로 멈추고, 문제 풀기에서는 "메모리 초과"로 채점합니다.
- Jyuno 1.8.0의 런타임 명령어(`Runtime` 묶음: `runtime.load`, `interpret` 등)는 켜지 않습니다. `interpret`가 새 스레드를 만드는데, 브라우저의 .NET은 스레드를 만들수 없기 때문입니다.
- 공유 버튼은 코드를 압축해서 주소(`#code=...`)에 담습니다. 작성 중인 코드는 브라우저에 자동 저장됩니다.

## 2.0 플레이그라운드는 어떻게 동작하나요?
한 프로젝트에 같은 NuGet 패키지의 두 버전(1.x와 2.0)을 넣을수 없으므로, 2.0 엔진은 따로 빌드한 .NET 런타임입니다.

- [`Next/JyunoNext.csproj`](Next/JyunoNext.csproj)는 NuGet의 `Jyuno` 2.0.0-preview.8을 참조하는 WebAssembly 프로젝트입니다. 게시하면 `_framework` 폴더가 `wwwroot/next-engine/_framework`로 복사되고(저장소에는 넣지 않음), 사이트를 게시할 때 함께 들어갑니다.
- 버전을 올릴 때는 `JyunoVersion`과 함께 구문 강조([`wwwroot/js/jyuno2-highlight.js`](wwwroot/js/jyuno2-highlight.js))의 키워드, 예제([`Engine/NextExamples.cs`](Engine/NextExamples.cs)), 소개 페이지([`Pages/Next.razor`](Pages/Next.razor))의 코드와 버전 기록을 새 문법에 맞춥니다. 언어 규칙이 바뀌면 예전 예제가 컴파일 오류가 될수 있으니 모두 다시 실행해 보세요.
- 2.0 플레이그라운드의 웹 워커([`wwwroot/js/jyuno-next-worker.js`](wwwroot/js/jyuno-next-worker.js))가 이 런타임을 띄우고, [`Next/NextSandbox.cs`](Next/NextSandbox.cs)의 `[JSExport]` 함수로 컴파일하고 실행합니다. 1.x 플레이그라운드와 같은 편집기, 터미널, 중지, 공유를 씁니다. ([`wwwroot/js/next-playground.js`](wwwroot/js/next-playground.js))
- 실행 방식은 `Interpret`, `JIT`(브라우저의 .NET도 Expression 트리를 컴파일함), `Native JS`(`runtime.GenerateJavaScript`로 바꾼 코드를 워커의 JS 엔진이 실행)입니다. AOT(C# 코드로 바꾸기)는 브라우저에서 실행할 방법이 없어서 없습니다.
- 라이브러리는 Console(항상), Math, Random, Time을 켜고 끌수 있습니다. 스레드(`JyunoLibrary.Thread`)는 브라우저의 .NET이 스레드를 만들수 없어서, `import`는 파일이 없어서 넣지 않습니다.
- 호스트 함수 예시는 `Game.Spawn`, `Game.Distance`(pure), `Game.MaxLevel`(상수)이고, Native JS에서는 워커가 같은 함수를 JS로 넘깁니다.
- 문자열 길이와 컬렉션 원소 수의 상한은 기본값(2^26) 대신 2^23입니다. 메모리 한도(`Runtime.MemoryLimit`, preview.6)는 쓰고 버린 값까지 더해서 오래 도는 정상 코드도 멈출수 있으므로 켜지 않았습니다.
- 2.0 프리뷰의 `new Runtime()`은 `Console.In`을 읽는데, 브라우저의 .NET에서는 `Console.In`이 `PlatformNotSupportedException`을 던집니다. 그래서 엔진은 시작할 때 `Console.SetIn(TextReader.Null)`을 먼저 부릅니다.

## 로컬에서 실행
.NET 11 SDK가 필요합니다. 2.0 플레이그라운드를 쓰려면 2.0 엔진을 먼저 한번 게시하세요. (2.0 엔진의 버전이나 `Next` 폴더를 바꿨을 때도 다시)
```
dotnet publish Next/JyunoNext.csproj -c Release
dotnet watch
```
NuGet에 아직 없는 Jyuno 버전은 Jyuno 저장소를 옆에 받아서 소스로 게시하세요.
```
git clone -b next https://github.com/jyunrcaea/Jyuno ../Jyuno
dotnet publish Next/JyunoNext.csproj -c Release -p:JyunoSource=../Jyuno/Jyuno.csproj
```

## 배포
`main` 브랜치에 푸시하면 GitHub Actions([`deploy.yml`](.github/workflows/deploy.yml))가 2.0 엔진과 사이트를 게시한 뒤 GitHub Pages에 배포합니다.
저장소 Settings → Pages 의 Source가 **GitHub Actions** 여야 합니다.
