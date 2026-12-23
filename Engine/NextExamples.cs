namespace JyunoWeb.Engine;

/// <summary>Jyuno 2.0 프리뷰 플레이그라운드의 예제. 모두 Interpret, JIT, Native JS에서 같은 결과를 냅니다.</summary>
public sealed record NextExample(string Id , string Group , string Title , string Description , string Code , string Stdin = "");

public static class NextExamples
{
    public static readonly NextExample Hello = new(
        "hello" ,
        "시작하기" ,
        "안녕, Jyuno 2.0!" ,
        "2.0은 중괄호 블록과 .NET 이름의 라이브러리를 씁니다. using Jyuno를 쓰면 Jyuno.Console.WriteLine을 Console.WriteLine으로 줄여 써요." ,
        """
        using Jyuno

        Console.WriteLine "안녕하세요, Jyuno 2.0!"
        name = "Jyunni"
        Console.WriteLine "반가워요, " + name + "님!"
        Console.WriteLine (String.Format "{0} + {1} = {2}" 600 14 (600 + 14))

        for i in Array.Range 3 {
            Console.WriteLine "중괄호 블록 " + (i + 1) + "번째"
        }
        """);

    public static readonly NextExample Types = new(
        "types" ,
        "시작하기" ,
        "타입과 타입 추론" ,
        "타입을 적지 않아도 처음 정해지는 곳에서 타입이 정해지고, 그 뒤로는 바뀌지 않아요. 물음표가 없는 타입에는 null을 넣을 수 없어요." ,
        """
        using Jyuno

        int x = 10              // 타입을 적은 변수
        y = 20                  // 타입이 아직 미정
        Console.WriteLine x + y // 여기서 y는 int가 됨

        ulong big = 30
        z = 40
        Console.WriteLine big + z   // z는 ulong

        auto f = 1.5f           // auto: 오른쪽 값의 타입 (float)
        const long Answer = 42  // 컴파일할 때 정해지는 상수
        Console.WriteLine f
        Console.WriteLine Answer

        // null 가능 타입: 물음표가 없으면 null을 넣을 수 없음
        int? count = null
        Console.WriteLine (count ?? -1)
        count = 7
        if count != null {
            Console.WriteLine count + 1     // 이 안에서 count는 int
        }
        string? nick = null
        Console.WriteLine (nick?.Length ?? 0)

        // 정수 넘침은 C#처럼 순환 (unchecked)
        int max = 2147483647
        Console.WriteLine max + 1
        """);

    public static readonly NextExample Functions = new(
        "functions" ,
        "시작하기" ,
        "함수, 람다, 함수 값" ,
        "함수는 '반환타입 이름 { 매개변수 => 본문 }'으로 선언하고, 어디에 있든 처음부터 부를 수 있어요. auto 함수는 인자 타입마다 따로 검사해요. :이름은 함수 값, { x => ... }는 람다예요." ,
        """
        using Jyuno

        Console.WriteLine (Fib 20)          // 함수 선언은 호이스팅: 아래에 있어도 부를 수 있음

        // auto 함수: 인자 타입마다 따로 검사 (제네릭 메서드처럼)
        auto Add2 { x, y =>
            return x + y
        }
        // 타입을 적은 함수
        long Fib { long n =>
            if n < 2 { return n }
            return (Fib n - 1) + (Fib n - 2)
        }
        // 본문이 식 하나면 return 생략
        auto Square { x => x * x }

        Console.WriteLine (Add2 1 2)
        Console.WriteLine (Add2 "a" "b")
        Console.WriteLine (Add2 1.5 2)
        Console.WriteLine (Square 12)

        // 함수 값과 람다
        f = :Add2
        Console.WriteLine (f 3 4)
        twice = { x => x * 2 }              // 람다를 변수에 대입 (대입한 뒤부터 씀)
        Console.WriteLine (twice 21)

        xs = [5, 3, 8, 1, 9, 2]             // 배열 long[]
        evens = xs.Filter { x => x % 2 == 0 }
        squares = xs.Map :Square
        Console.WriteLine evens
        Console.WriteLine squares
        Console.WriteLine (xs.Fold 0 { acc, x => acc + x })

        // 바깥 변수를 붙잡는 람다
        total = 0
        xs.Iter { x =>
            total += x
        }
        Console.WriteLine "합계 " + total
        """);

    public static readonly NextExample Arrays = new(
        "arrays" ,
        "시작하기" ,
        "배열과 Array 모듈" ,
        "타입을 적지 않은 [1, 2, 3]은 배열이에요. xs[^1], 슬라이스 xs[1..^1], 스프레드 [0, ...xs]를 쓰고, F#의 Array 모듈 함수(Map, Filter, Fold, Zip, Windowed 등)를 멤버처럼 불러요. (preview.5)" ,
        """
        using Jyuno

        xs = [5, 3, 8, 1, 9, 2]            // 타입을 적지 않은 [...]는 배열 (long[])
        Console.WriteLine xs[0] + " " + xs[^1]   // 처음과 끝에서 첫째
        Console.WriteLine xs[1..^1]        // 슬라이스
        Console.WriteLine [0, ...xs, 10]   // 스프레드

        dp = long[xs.Length + 1]           // 길이를 정한 배열, 모두 0
        for i in Array.Range xs.Length {
            dp[i + 1] = dp[i] + xs[i]      // 누적 합
        }
        Console.WriteLine dp

        // F#의 Array 모듈: xs.Map f는 Array.Map xs f와 같음
        Console.WriteLine (xs.Map { x => x * x })
        Console.WriteLine (xs.Filter { x => x % 2 == 1 })
        Console.WriteLine (xs.Fold 0 { acc, x => acc + x })
        Console.WriteLine (xs.SortBy { x => -x })
        Console.WriteLine ((xs.TryFind { x => x > 100 }) ?? -1) // 찾지 못하면 null
        Console.WriteLine (Array.Zip xs (xs.Map { x => x * 10 }))
        Console.WriteLine (xs.Windowed 3)
        parts = xs.Partition { x => x % 2 == 1 }
        Console.WriteLine "홀수 " + parts.Item1 + ", 짝수 " + parts.Item2

        // 리스트가 필요하면 받는 자리에 타입을 적음
        List<string> names = ["mimi", "bo"]
        names.Add "ro"
        Console.WriteLine names
        """);

    public static readonly NextExample Control = new(
        "control" ,
        "시작하기" ,
        "제어문과 예외" ,
        "if/else if, for, repeat, try/catch/finally, throw, ttl을 씁니다. Array.Range 1 15는 1부터 15개예요. (goto는 2.0에 없어요)" ,
        """
        using Jyuno

        for i in Array.Range 1 15 {        // 1부터 15개
            if i % 15 == 0 {
                Console.WriteLine "FizzBuzz"
            } else if i % 3 == 0 {
                Console.WriteLine "Fizz"
            } else if i % 5 == 0 {
                Console.WriteLine "Buzz"
            } else {
                Console.WriteLine i
            }
        }

        repeat 3 { Console.Write "야호 " }
        Console.WriteLine

        // try / catch / finally와 throw
        int Divide { int a, int b =>
            if b == 0 { throw "0으로 나눌 수 없어요" }
            return a / b
        }
        try {
            Console.WriteLine (Divide 10 2)
            Console.WriteLine (Divide 1 0)
        } catch e {
            Console.WriteLine "잡음: " + e.Message + " (" + e.Line + "번 줄)"
        } finally {
            Console.WriteLine "finally는 항상 돕니다"
        }

        // ttl: 시간이 지나면 블록을 빠져나감
        n = 0
        ttl 0.1 {
            while true { n += 1 }
        }
        Console.WriteLine "0.1초 동안 " + (n > 0 ? "열심히" : "조금") + " 돌았어요"
        """);

    public static readonly NextExample EnumSwitch = new(
        "enum-switch" ,
        "시작하기" ,
        "enum과 switch" ,
        "enum은 이름이 붙은 상수의 묶음이고, switch는 맞는 케이스 하나를 값으로 쓰거나 문장으로 실행해요. '상수 => continue'는 다음 케이스로 이어집니다. (preview.7)" ,
        """
        using Jyuno

        enum Rank {
            Bronze = 1
            Silver              // 값이 없으면 앞의 값 + 1
            Gold
            10 = Master         // 값을 앞에 써도 됨
        }
        enum Op { base = string, Add = "+", Sub = "-", Mul = "*" }

        // 함수의 본문이 switch 하나면 그 값을 반환
        string Title { Rank r => switch r [
            Rank.Bronze => "브론즈"
            Rank.Silver => "실버"
            Rank.Gold => "골드"
            Rank.Master => "마스터"
            "랭크 " + r         // 상수가 없는 마지막 케이스: 기본값
        ] }
        Console.WriteLine (Title Rank.Gold)
        Console.WriteLine (Title 7)
        Console.WriteLine Rank.Silver + Rank.Master     // 읽은 값은 상수 그대로

        int Calc { Op op, int a, int b => switch op [
            Op.Add => a + b
            Op.Sub => a - b
            Op.Mul => a * b
            throw "모르는 연산: " + op
        ] }
        for op in ["+", "-", "*", "/"] {
            try {
                Console.WriteLine "7 " + op + " 3 = " + (Calc op 7 3)
            } catch e {
                Console.WriteLine e.Message
            }
        }

        // 문장으로 쓰는 switch: 기본 케이스가 없어도 됨
        for day in Array.Range 1 7 {
            switch day [
                6 => continue               // 다음 케이스의 본문으로
                7 { Console.WriteLine day + "일: 쉬는 날" }
                5 { Console.WriteLine day + "일: 불금" }
            ]
        }
        """);

    public static readonly NextExample Input = new(
        "input" ,
        "시작하기" ,
        "입력 받기" ,
        "Console.ReadLine은 오른쪽 '입력' 칸의 내용을 한 줄씩 읽어요. 입력이 끝나면 빈 문자열이에요." ,
        """
        using Jyuno

        // 입력 칸의 내용을 한 줄씩 읽습니다
        n = Convert.ToInt32 Console.ReadLine
        nums = Console.ReadLine.Split " "
        long sum = 0
        for i in Array.Range n {
            sum += Convert.ToInt64 nums[i]
        }
        Console.WriteLine "합: " + sum
        name = Console.ReadLine
        Console.WriteLine "안녕, " + name + "!"
        """ ,
        "5\n1 2 3 4 5\nJyunni\n");

    public static readonly NextExample Classes = new(
        "classes" ,
        "타입 만들기" ,
        "클래스, 상속, 인터페이스" ,
        "클래스의 본문이 곧 생성자이고, base = 부모 인자로 상속해요. 모든 메서드는 가상 함수이고, a -> Cat은 실패하면 null인 형변환이에요." ,
        """
        using Jyuno

        class Animal { sound =>              // 본문이 곧 생성자
            string Sound = sound             // 생성자에서 대입한 이름이 필드
            void Play { Console.WriteLine Sound }
            string Describe { return "Animal " + Sound }
        }

        class Cat {
            base = Animal "meow"             // 상속: 부모 생성자의 인자
            Lives = 9
            void Play {                      // 모든 메서드는 가상 함수
                Console.WriteLine "Cat: " + base.Sound
                base.Play                    // 부모의 것
            }
        }

        c = Cat
        Animal a = c                         // 업캐스팅은 암묵적
        a.Play                               // Cat의 Play
        Console.WriteLine a.Describe

        Cat? back = a -> Cat                 // 다운캐스팅: 실패하면 null
        Console.WriteLine (back != null)
        Console.WriteLine c                  // 객체 출력

        // 인터페이스
        interface IShape { double Area }
        class Circle { double r =>
            this IShape
            double R = r
            double Area { return 3.14159 * R * R }
        }
        class Rect { double w, double h =>
            this IShape
            double W = w
            double H = h
            double Area { return W * H }
        }
        List<IShape> shapes = [Circle 1.0, Rect 2.0 3.0]
        for s in shapes {
            Console.WriteLine (String.Format "{0:F2}" s.Area)
        }
        """);

    public static readonly NextExample Structs = new(
        "structs" ,
        "타입 만들기" ,
        "구조체는 값, 클래스는 참조" ,
        "구조체는 변수에 넣을 때마다 복사되고 ==는 필드를 비교해요. 클래스는 같은 객체를 가리키고 ==는 같은 객체인지 봐요." ,
        """
        using Jyuno

        // 구조체는 값: 넣을 때마다 복사
        struct Vec { double x, double y =>
            double X = x
            double Y = y
            void Move { double dx, double dy =>
                X += dx
                Y += dy
            }
        }
        // 클래스는 참조: 같은 객체를 가리킴
        class Box { double x =>
            double X = x
        }

        p = Vec 1.0 2.0
        q = p
        q.X = 100.0
        Console.WriteLine p              // p는 그대로
        Console.WriteLine q

        b1 = Box 1.0
        b2 = b1
        b2.X = 100.0
        Console.WriteLine b1.X           // b1도 바뀜

        p.Move 0.5 0.5                   // 메서드는 그 변수의 값을 바꿈
        Console.WriteLine p
        Console.WriteLine p == (Vec 1.5 2.5)    // 구조체의 ==는 필드 비교
        Console.WriteLine b1 == (Box 100.0)     // 클래스의 ==는 같은 객체인지
        """);

    public static readonly NextExample Operators = new(
        "operators" ,
        "타입 만들기" ,
        "연산자 오버로드, 프로퍼티, 인덱서" ,
        "반환타입 operator+ { a, b => ... }로 연산자를 정의하고, get/set이 있는 프로퍼티와 this[] 인덱서를 만들어요. private 멤버는 타입 안에서만 보여요. (preview.5)" ,
        """
        using Jyuno

        struct Vec2 { double x, double y =>
            X = x
            Y = y
            Vec2 operator* { Vec2 a, double k => Vec2 (a.X * k) (a.Y * k) }
        }
        Vec2 operator+ { Vec2 a, Vec2 b => Vec2 (a.X + b.X) (a.Y + b.Y) }   // 식 하나면 return 생략
        Vec2 operator- { Vec2 a => Vec2 (-a.X) (-a.Y) }                     // 단항

        p = (Vec2 1 2) + (Vec2 3 4)
        Console.WriteLine p
        Console.WriteLine p * 2
        p += Vec2 1 1                       // 복합 대입도 됨
        Console.WriteLine (-p)

        class Temperature {
            private celsius = 0.0           // private 필드
            double Celsius, get { celsius }, set { v =>
                if v < -273.15 { throw "절대 영도보다 낮아요" }
                celsius = v
            }
            double Fahrenheit, get { celsius * 9 / 5 + 32 }, set { f => Celsius = (f - 32) * 5 / 9 }
        }
        t = Temperature
        t.Fahrenheit = 212
        Console.WriteLine t.Celsius
        t.Celsius += 5                      // get으로 읽고 set으로 씀
        Console.WriteLine t.Fahrenheit
        try {
            t.Celsius = -300
        } catch e {
            Console.WriteLine "잡음: " + e.Message
        }

        class BitSet { size =>
            private data = int[] ((size + 31) / 32)
            bool this[], get { i => (data[i / 32] & (1 << (i % 32))) != 0 }, set { i, on =>
                if on { data[i / 32] |= 1 << (i % 32) } else { data[i / 32] &= ~(1 << (i % 32)) }
            }
        }
        b = BitSet 100
        b[40] = true
        b[7] = true
        b[7] = false
        Console.WriteLine b[40] + " " + b[7]
        """);

    public static readonly NextExample Generics = new(
        "generics" ,
        "타입 만들기" ,
        "제네릭" ,
        "함수와 타입에 타입 매개변수 <T>를 써요. 타입 인자는 인자에서 추론하고, 제약은 꺾쇠 안의 이름 앞에 <INumber T>처럼 적어요. 제네릭 인터페이스, 상속, 메서드, 연산자도 됩니다. (preview.6, preview.7)" ,
        """
        using Jyuno

        // 제네릭 함수: 타입 인자는 부를 때 추론. INumber는 숫자만 받는 제약
        T Max<INumber T> { T a, T b => a > b ? a : b }
        Console.WriteLine (Max 3 9)
        Console.WriteLine (Max 1 2.5)           // 넓은 쪽인 double
        Console.WriteLine (Max<int> 3 9)        // 직접 적어도 됨

        // 제네릭 타입과 메서드, 그 안의 연산자
        struct Vec<INumber T> { T x, T y =>
            X = x
            Y = y
            Vec<T> operator+ { Vec<T> a, Vec<T> b => Vec (a.X + b.X) (a.Y + b.Y) }
        }
        Console.WriteLine (Vec 1 2) + (Vec 3 4)
        Console.WriteLine (Vec 0.5 1.5) + (Vec 1.0 1.0)

        class Box<T> { T v =>
            V = v
            Box<U> Map<U> { Func<T, U> f => Box (f V) }
        }
        b = Box 20
        Console.WriteLine (b.Map { x => "#" + x }).V    // Box<string>

        // 제네릭 상속과 인터페이스
        interface ISource<T> { T Next }
        class Counter<T> { T start, T step =>
            this ISource<T>
            Cur = start
            Step = step
            T Next {
                r = Cur
                Cur = Cur + Step
                return r
            }
        }
        class Evens {
            base = Counter<int> 0 2
        }
        int Take3 { ISource<int> s => s.Next + s.Next + s.Next }
        Console.WriteLine (Take3 Evens)                 // 0 + 2 + 4
        """);

    public static readonly NextExample Namespaces = new(
        "namespaces" ,
        "타입 만들기" ,
        "네임스페이스와 const" ,
        "namespace로 이름을 묶고, 안쪽에서는 바깥 네임스페이스 기준의 이름으로, ::는 전역부터 찾아요." ,
        """
        using Jyuno

        namespace Shop {
            const double Tax = 0.1
            namespace Items {
                double Price { string name =>
                    if name == "apple" { return 1.2 }
                    if name == "melon" { return 3.5 }
                    return 0.0
                }
            }
            double Total { List<string> names =>
                double sum = 0.0
                for n in names { sum += Items.Price n }   // 바깥 네임스페이스 기준의 이름
                return sum * (1.0 + Tax)
            }
            void Log { string msg =>
                ::Jyuno.Console.WriteLine "[Shop] " + msg   // ::는 전역부터 찾음
            }
        }

        Shop.Log "계산 시작"
        Console.WriteLine (Shop.Items.Price "melon")
        Console.WriteLine (String.Format "{0:F2}" (Shop.Total ["apple", "melon", "apple"]))
        """);

    public static readonly NextExample Collections = new(
        "collections" ,
        "표준 라이브러리" ,
        "컬렉션" ,
        "[\"키\": 값]은 Dictionary, HashSet, Queue, PriorityQueue와 GroupBy 같은 리스트 함수를 써요. Dictionary는 넣은 순서로 돌아요." ,
        """
        using Jyuno

        ages = ["mimi": 3, "bo": 5]          // Dictionary<string, long>
        ages["ro"] = 9
        ages["mimi"] += 1
        for p in ages {
            Console.WriteLine (p.Key + " = " + p.Value)
        }
        Console.WriteLine (ages.GetOrDefault "zz" 0)

        HashSet<int> seen
        for n in [3, 1, 3, 2, 1] {
            if seen.Add n { Console.Write n + " " }
        }
        Console.WriteLine

        q = Queue.New
        q.Enqueue "first"
        q.Enqueue "second"
        Console.WriteLine q.Dequeue

        PriorityQueue<string, int> jobs
        jobs.Enqueue "청소" 3
        jobs.Enqueue "급한 일" 1
        jobs.Enqueue "점심" 2
        while jobs.Count > 0 {
            Console.WriteLine jobs.Dequeue
        }

        words = ["kiwi", "apple", "fig", "banana", "cherry"]
        byLength = words.GroupBy { w => w.Length }
        for g in byLength {
            Console.WriteLine (g.Item1 + ": " + g.Item2)
        }
        """);

    public static readonly NextExample Json = new(
        "json" ,
        "표준 라이브러리" ,
        "Json" ,
        "Json.Stringify는 클래스를 필드 이름 순서로 바꾸고, Json.Deserialize는 받는 자리의 타입으로 읽어요. 타입이 틀리면 어느 자리인지 알려줘요." ,
        """
        using Jyuno

        class Pet { name, age =>
            string Name = name
            int Age = age
            List<string> Tags = []
        }

        p = Pet "Mimi" 3
        p.Tags.Add "cat"
        text = Json.Stringify p
        Console.WriteLine text
        Console.WriteLine (Json.Stringify p 2)

        Pet q = Json.Deserialize text        // 받는 자리의 타입으로 읽음
        Console.WriteLine q.Name + " / " + q.Age

        j = Json.Parse "{\"items\": [{\"id\": 7}, {\"id\": 8}], \"ok\": true}"
        Console.WriteLine j["items"][0]["id"].Int
        Console.WriteLine (j.Has "ok")
        for item in j["items"] {
            Console.WriteLine item
        }

        try {
            List<int> nums = Json.Deserialize "[1, 2, \"three\"]"
        } catch e {
            Console.WriteLine e.Message
        }
        """);

    public static readonly NextExample Datetime = new(
        "datetime" ,
        "표준 라이브러리" ,
        "날짜, 시간, 서식" ,
        "DateTime, TimeSpan, String.Format, StringBuilder, 시드를 정한 Random, Base64, SHA-256. 시드를 정한 난수는 네 실행 방식 모두 같은 수열이에요." ,
        """
        using Jyuno

        d = DateTime.New 2024 2 29 13 5 9
        Console.WriteLine d
        Console.WriteLine (d.AddMonths 1)
        Console.WriteLine (d.ToString "yyyy/MM/dd ddd HH:mm")
        span = (DateTime.New 2025 1 1) - d
        Console.WriteLine (String.Format "{0:F1}일 남음" span.TotalDays)
        t = TimeSpan.FromMinutes 90
        Console.WriteLine (d + t)

        Console.WriteLine (String.Format "[{0,6}] [{1,-6}] {2:X4}" 42 "left" 255)
        Console.WriteLine (String.Format "{0:N0}원" 1234567)
        Console.WriteLine (Convert.ToString 0.256 "0.0%")

        sb = StringBuilder.New
        for i in Array.Range 5 {
            sb.Append i
            sb.Append ","
        }
        Console.WriteLine sb.ToString

        rng = Random.New 42                  // 같은 시드는 어디서나 같은 수열
        Console.WriteLine (rng.Next 100)
        Console.WriteLine (Base64.Encode "안녕")
        Console.WriteLine (Hash.Sha256 "abc")
        """);

    public static readonly NextExample Bigint = new(
        "bigint" ,
        "표준 라이브러리" ,
        "bigint: 큰 정수" ,
        "10n처럼 n을 붙이면 크기 제한 없는 정수예요. 정수와 섞으면 bigint가 돼요." ,
        """
        using Jyuno

        bigint Factorial { int n =>
            bigint r = 1n
            for i in Array.Range 1 n { r *= i }    // 1부터 n개
            return r
        }
        Console.WriteLine (Factorial 50)

        // 피보나치 200번째
        a = 0n
        b = 1n
        repeat 200 {
            next = a + b
            a = b
            b = next
        }
        Console.WriteLine a
        Console.WriteLine (BigInt.ModPow 2n 1000n 1000000007n)
        Console.WriteLine (BigInt.Gcd 1071n 462n)
        """);

    public static readonly NextExample Constexpr = new(
        "constexpr" ,
        "컴파일과 실행" ,
        "constexpr과 const" ,
        "constexpr 함수를 상수 인자로 부르면 컴파일할 때 계산해요. constexpr 매개변수는 상수만 받고, constexpr 컬렉션은 원소까지 상수예요. (매개변수와 컬렉션은 preview.7)" ,
        """
        using Jyuno

        // constexpr 함수를 상수 인자로 부르면 컴파일할 때 계산
        constexpr long Pow2 { int n =>
            long r = 1
            repeat n { r *= 2 }
            return r
        }
        constexpr string Greeting { string who =>
            return "Hello, " + who + "!"
        }

        const long Kilo = Pow2 10
        Console.WriteLine Kilo
        Console.WriteLine (Greeting "Jyuno")

        // 인자가 상수가 아니면 실행할 때 보통 호출
        for i in Array.Range 4 {
            Console.Write (Pow2 i) + " "
        }
        Console.WriteLine

        // constexpr 컬렉션: 원소와 Length도 상수
        constexpr fibo = [0, 1, 1, 2, 3, 5, 8]
        const int Last = fibo[^1]
        Console.WriteLine Last + ", " + fibo.Length + "개"
        copy = fibo             // 변수에 넣을 때만 복사
        copy[0] = 100
        Console.WriteLine copy[0] + ", 원래 값은 " + fibo[0]

        // constexpr 매개변수: 그 인자는 컴파일할 때 정해져야 함 (함수는 실행할 때 부름)
        void Log { constexpr string tag, msg => Console.WriteLine "[" + tag + "] " + msg }
        auto Pick { constexpr int[] table, int i => table[i % table.Length] }
        for i in Array.Range 3 {
            Log "피보나치" (Pick fibo i + 5)
        }
        """);

    public static readonly NextExample TypeErrors = new(
        "type-errors" ,
        "컴파일과 실행" ,
        "실행 전에 잡는 타입 오류" ,
        "2.0은 실행하기 전에 문법, 이름, 타입을 검사해서 오류를 한꺼번에 알려줘요. 오류가 있으면 첫 줄도 실행되지 않아요." ,
        """
        using Jyuno

        // 2.0은 실행하기 전에 타입을 검사합니다.
        // 아래 오류는 모두 실행 전에 한꺼번에 나오고, 첫 줄의 출력도 찍히지 않아요.
        Console.WriteLine "이 줄은 실행되지 않아요"

        int x = "hello"
        string s = 10
        y = undefinedName + 1
        int? maybe = null
        int sure = maybe
        """);

    public static readonly NextExample Host = new(
        "host" ,
        "컴파일과 실행" ,
        "호스트 함수 (Game.*)" ,
        "Game.Spawn, Game.Distance, Game.MaxLevel은 이 사이트가 C#의 AddFunction, AddConstant로 넣은 이름이에요. 샌드박스 설정에서 끄면 없는 이름이 돼요." ,
        """
        using Jyuno
        using Game

        // Game.* 는 이 사이트(호스트 프로그램)가 C#에서 넣어 준 함수와 상수입니다.
        //   runtime.AddFunction("Game.Spawn", (string name, int count) => ...)
        //   runtime.AddFunction("Game.Distance", (double x, double y) => ..., pure: true)
        //   runtime.AddConstant("Game.MaxLevel", 99)
        Console.WriteLine "최대 레벨: " + MaxLevel
        total = Spawn "slime" 3
        total = Spawn "goblin" 2
        Console.WriteLine "지금까지 " + total + "마리"

        // pure 함수에 상수 인자를 주면 컴파일할 때 미리 계산합니다
        Console.WriteLine (Distance 3.0 4.0)

        // 호스트 함수가 던진 예외는 스크립트의 catch로 잡을 수 없어요
        try {
            Spawn "dragon" (-1)
        } catch e {
            Console.WriteLine "여기는 오지 않아요"
        }
        """);

    public static readonly NextExample Bench = new(
        "bench" ,
        "컴파일과 실행" ,
        "실행 방식 비교 (소수 체)" ,
        "같은 코드를 Interpret, JIT, Native JS로 바꿔 가며 실행해 보세요. 결과는 같고 시간만 달라요." ,
        """
        using Jyuno

        // 에라토스테네스의 체: 실행 방식(Interpret, JIT, Native JS)을 바꿔 가며 시간을 비교해 보세요
        int CountPrimes { int limit =>
            bool[] composite = Array.New limit + 1
            int count = 0
            int i = 2
            while i <= limit {
                if !composite[i] {
                    count += 1
                    if i <= limit / i {
                        int j = i * i
                        while j <= limit {
                            composite[j] = true
                            j += i
                        }
                    }
                }
                i += 1
            }
            return count
        }

        w = Stopwatch.StartNew
        Console.WriteLine "200만 이하의 소수: " + (CountPrimes 2000000) + "개"
        Console.WriteLine "걸린 시간: " + w.ElapsedMilliseconds + "ms"
        """);

    public static readonly IReadOnlyList<NextExample> All = [Hello , Types , Functions , Arrays , Control , EnumSwitch , Input , Classes , Structs , Operators , Generics , Namespaces , Collections , Json , Datetime , Bigint , Constexpr , TypeErrors , Host , Bench];

    public static IEnumerable<(string Group, IEnumerable<NextExample> Items)> Groups =>
        All.GroupBy(e => e.Group).Select(g => (g.Key, (IEnumerable<NextExample>)g));

    public static NextExample? Find(string? id) => All.FirstOrDefault(e => e.Id == id);
}
