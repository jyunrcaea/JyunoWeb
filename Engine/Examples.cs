namespace JyunoWeb.Engine;

public sealed record Example(string Id , string Title , string Description , string Code , string Stdin = "" , SandboxOptions? Options = null);

public static class Examples
{
    public static readonly Example Hello = new(
        "hello" ,
        "안녕, Jyuno!" ,
        "한 줄에 명령어 하나. 함수 이름 뒤에 인자를 공백으로 나열하면 됩니다." ,
        """
        console.writeline "안녕하세요, Jyuno!"
        name = "Jyunni"
        console.writeline "반가워요, {1}님!" name
        console.writeline "오늘의 숫자는 {1} 입니다." (add 600 14)
        """);

    public static readonly Example Arithmetic = new(
        "arithmetic" ,
        "변수와 계산" ,
        "+, -, *, /, % 연산자로 계산합니다. (1.6.0) 같은 계산을 하는 add, sub, mul, div, mod 함수도 그대로 쓸수 있고, 문자열이 섞이면 문자열로 이어 붙여요." ,
        """
        a = 17
        b = 5
        console.writeline "a + b = {1}" (a + b)
        console.writeline "a - b = {1}" (a - b)
        console.writeline "a * b = {1}" (a * b)
        console.writeline "a / b = {1}" (a / b)
        console.writeline "a % b = {1}" (a % b)
        console.writeline "실수 나눗셈: {1}" ((double a) / b)
        console.writeline "add 함수로도: {1}" (add a b)
        console.writeline "숫자 + 문자열: {1}" (1 + "2")
        console.writeline "문자열 빼기: {1}" ("Jyunni" - "n")
        console.writeline ("=-" * 15)
        """);

    public static readonly Example Gugudan = new(
        "gugudan" ,
        "구구단 (repeat)" ,
        "repeat (횟수) ... end 로 정해진 횟수만큼 반복합니다. 반복문은 얼마든지 중첩할수 있어요." ,
        """
        dan = 2
        repeat 8
            console.writeline "── {1}단 ──" dan
            i = 1
            repeat 9
                console.writeline "{1} x {2} = {3}" dan i (mul dan i)
                i = add i 1
            end
            dan = add dan 1
        end
        """);

    public static readonly Example FizzBuzz = new(
        "fizzbuzz" ,
        "FizzBuzz (while, if)" ,
        "while은 값이 참인 동안 반복합니다. null, false, 0, 빈 문자열이 아니면 모두 참이에요." ,
        """
        n = 1
        left = 30
        while left
            if (equal (mod n 15) 0)
                console.writeline "FizzBuzz"
            else
                if (equal (mod n 3) 0)
                    console.writeline "Fizz"
                else
                    if (equal (mod n 5) 0)
                        console.writeline "Buzz"
                    else
                        console.writeline n
                    end
                end
            end
            n = add n 1
            left = sub left 1
        end
        """);

    public static readonly Example Functions = new(
        "functions" ,
        "함수와 재귀" ,
        "func 이름 ... endfunc 로 함수를 만들고, param 으로 인자를 받습니다. 재귀 호출도 됩니다." ,
        """
        func fact
            param n
            if (equal n 0)
                return 1
            end
            return (mul n (fact (sub n 1)))
        endfunc

        func fib
            param n
            if (equal n 0)
                return 0
            end
            if (equal n 1)
                return 1
            end
            return (add (fib (sub n 1)) (fib (sub n 2)))
        endfunc

        console.writeline "10! = {1}" (fact 10)
        console.write "피보나치: "
        i = 0
        repeat 15
            console.write "{1} " (fib i)
            i = add i 1
        end
        console.writeline
        """);

    public static readonly Example Goto = new(
        "goto" ,
        "레이블과 goto" ,
        "이름: 으로 레이블을 만들고 goto 로 그 줄로 이동합니다. 줄 번호는 0부터 셉니다." ,
        """
        count = 5
        loop:
        console.writeline "카운트다운: {1}" count
        count = sub count 1
        if count
            goto loop
        end
        console.writeline "발사! 🚀"
        """);

    public static readonly Example Stars = new(
        "stars" ,
        "트리 그리기" ,
        "mul 에 문자열과 정수를 넣으면 문자열을 반복합니다." ,
        """
        size = 8
        i = 1
        repeat size
            spaces = mul " " (sub size i)
            stars = mul "*" (sub (mul i 2) 1)
            console.writeline (add spaces stars)
            i = add i 1
        end
        console.writeline (add (mul " " (sub size 2)) "|||")
        """);

    public static readonly Example Input = new(
        "input" ,
        "입력 받기" ,
        "console.readline 은 오른쪽 아래 '입력' 칸에 적은 내용을 한 줄씩 읽어옵니다." ,
        """
        console.write "이름을 입력하세요: "
        name = console.readline
        console.write "나이를 입력하세요: "
        age = int (console.readline)
        console.writeline "{1}님, 10년 뒤에는 {2}살이네요!" name (add age 10)
        """ ,
        "Jyunni\n20");

    public static readonly Example Constants = new(
        "constants" ,
        "상수와 삭제" ,
        "(값) = (이름) 은 상수 선언, (이름) = 은 삭제입니다. 마지막 줄은 상수에 대입해서 일부러 오류를 냅니다." ,
        """
        3.14 = pi
        console.writeline "pi = {1}" pi
        temp = 100
        console.writeline "temp 삭제: {1}" (temp =)
        console.writeline "한번 더 삭제: {1}" (temp =)
        console.writeline "이제 상수 pi에 값을 대입해볼게요..."
        pi = 3
        """);

    public static readonly Example Math = new(
        "math" ,
        "수학 명령어" ,
        "Math 명령어 묶음을 켜면 math.* 함수와 상수를 쓸수 있습니다." ,
        """
        console.writeline "원주율: {1}" math.pi
        console.writeline "sin(π/2) = {1}" (math.sin (div math.pi 2))
        console.writeline "2^10 = {1}" (math.pow 2 10)
        console.writeline "log10(1000) = {1}" (math.log 1000)
        console.writeline "log2(1024) = {1}" (math.log2 1024)
        console.writeline "|-614| = {1}" (math.abs -614)
        """);

    public static readonly Example Sandbox = new(
        "sandbox" ,
        "샌드박스: 없는 명령어" ,
        "호스트가 제공하지 않은 명령어는 존재하지 않는 함수일 뿐입니다. 설정에서 '파일'을 켜고 다시 실행해 보세요. (브라우저 안의 가상 디스크라 안전해요)" ,
        """
        console.writeline "스크립트가 파일에 접근해 보려고 합니다..."
        file.write "/tmp/secret.txt" "몰래 쓴 내용"
        console.writeline "파일 쓰기 성공: {1}" (file.read "/tmp/secret.txt")
        """);

    public static readonly Example Files = new(
        "files" ,
        "파일과 경로" ,
        "샌드박스 설정에서 'File'을 켜고 실행하세요. 브라우저 안의 가상 디스크에 폴더와 파일을 만들고, 줄 단위로 쓰고 읽은 뒤 지워요. path.*와 file.readlines, directory.create 같은 명령어는 1.7.1부터 쓸수 있어요." ,
        """
        // 설정에서 File을 켜고 실행하세요. (브라우저 안의 가상 디스크)
        dir = path.combine (path.temp) "jyuno-notes"
        directory.create dir
        note = path.combine dir "todo.txt"
        file.writelines note (list "Jyuno 1.9.0 써보기" "파일 명령어 익히기")
        file.appendlines note "가이드 읽기"
        for line (file.readlines note)
            console.writeline "- {1}" line
        end
        console.writeline "{1}: {2}바이트, 확장자 {3}" (path.filename note) (file.size note) (path.extension note)
        file.copy note (path.changeext note ".bak")
        for f (directory.files dir)
            console.writeline "폴더 안: {1}" (path.filename f)
        end
        directory.remove dir true
        if !(directory.exist dir)
            console.writeline "다 쓴 폴더는 지웠어요."
        end
        """);

    public static readonly Example Host = new(
        "host" ,
        "호스트 함수: 숫자 맞히기" ,
        "random 은 Jyuno 기본 명령어가 아니라 이 웹사이트(C#)가 runtime.AddFunction 으로 추가한 함수입니다. (less 는 1.3.2부터 기본 명령어예요)" ,
        """
        secret = random 1 101
        low = 1
        high = 100
        tries = 0
        console.writeline "1부터 100 사이의 숫자를 이분 탐색으로 맞혀볼게요."
        while true
            guess = div (add low high) 2
            tries = add tries 1
            if (equal guess secret)
                console.writeline "{1}? 정답! {2}번 만에 맞혔어요." guess tries
                break
            end
            if (less guess secret)
                console.writeline "{1}? 더 커요" guess
                low = add guess 1
            else
                console.writeline "{1}? 더 작아요" guess
                high = sub guess 1
            end
        end
        """);

    public static readonly Example Infinite = new(
        "infinite" ,
        "무한 반복과 중지" ,
        "Jyuno는 웹 워커에서 돌아가서 무한 반복에도 화면이 멈추지 않아요. 중지 버튼을 눌러 보세요." ,
        """
        i = 0
        while true
            i = add i 1
            if (equal (mod i 5000) 0)
                console.writeline "{1}번째 반복 중... (중지 버튼을 눌러보세요)" i
            end
        end
        """);

    public static readonly Example MemoryLimit = new(
        "memory-limit" ,
        "메모리 한도" ,
        "이 사이트는 스크립트가 붙잡을수 있는 메모리를 256MB로 제한해요. 문자열을 두배씩 늘려 모으면, 브라우저 탭이 죽기 전에 오류로 멈춰요. 이 오류는 try로 잡을수 없습니다. (1.7.0)" ,
        """
        s = "Jyuno!"
        parts = list
        try
            while true
                s = s + s
                list.push parts s
                console.writeline "{1}번째: {2}글자" (length parts) (length s)
            end
        catch e
            console.writeline "이 줄은 실행되지 않아요."
        tried
        """);

    public static readonly Example Ttl = new(
        "ttl" ,
        "시간 제한 ttl" ,
        "ttl (초) ~ endttl 사이는 정한 시간 동안만 실행되고, 시간이 지나면 endttl 다음 줄로 넘어가요. 시간 초과는 오류가 아니니 끝났는지는 변수로 확인합니다. (1.7.0)" ,
        """
        func sum_to
            param n
            total = 0
            i = 1
            while i <= n
                total += i
                i += 1
            end
            return total
        endfunc

        for n (list 1000 1000000000)
            done = false
            ttl 0.3
                result = sum_to n
                done = true
            endttl
            if done
                console.writeline "1부터 {1}까지의 합은 {2}" n result
            else
                console.writeline "1부터 {1}까지는 0.3초 안에 다 더하지 못했어요." n
            end
        end
        """);

    public static readonly Example TryCatch = new(
        "try-catch" ,
        "예외 처리 try / catch" ,
        "try ~ catch 사이에서 오류가 나면 catch ~ tried 사이를 실행해요. throw로 문자열이나 구조체 값 같은 아무 값이나 던질수 있고, 함수 안에서 던진 값도 바깥의 try가 받습니다. (1.7.0)" ,
        """
        balance = 100
        func withdraw
            param amount
            if amount <= 0
                throw "0원보다 많이 꺼내야 해요."
            end
            if amount > balance
                throw "잔액이 부족합니다. (남은 돈 " + balance + "원)"
            end
            balance -= amount
        endfunc

        for amount (list 30 500 -5 50)
            try
                withdraw amount
                console.writeline "{1}원을 꺼냈어요. 남은 돈: {2}원" amount balance
            catch e
                console.writeline "{1}원을 꺼내지 못했어요: {2}" amount e
            tried
        end

        try
            zero = 0
            console.writeline (10 / zero)
        catch e
            console.writeline "내장 함수의 오류도 잡아요: {1}" e
        tried
        """);

    public static readonly Example Arrays = new(
        "arrays" ,
        "배열과 리스트 (1.2.0)" ,
        "array / list 로 만들고, '변수 인덱스'로 읽고 '변수 인덱스 값'으로 씁니다. add 는 이어붙이기, sub 는 차집합이에요." ,
        """
        scores = array 90 75 100 60
        console.writeline "학생 수: {1}" (length scores)
        console.writeline "첫번째 점수: {1}" (scores 0)
        scores 1 80
        console.writeline "고친 두번째 점수: {1}" (scores 1)

        func show
            param items
            local text = ""
            for x items
                text = add text x " "
            end
            return text
        endfunc

        console.writeline "점수: {1}" (show scores)
        more = add scores (array 85 95) 70
        console.writeline "이어붙이기: {1}" (show more)
        console.writeline "차집합: {1}" (show (sub (array 1 2 3 2 4) (array 2 4)))

        names = list "jyunni" "jyuno"
        names = add names "playground"
        console.writeline "리스트: {1}({2}개)" (show names) (length names)
        """);

    public static readonly Example Split = new(
        "split" ,
        "문자열 나누기와 for (1.3.0)" ,
        "div (문자열) (구분자) 는 문자열을 나눈 배열을 돌려줍니다. for 는 배열, 리스트, 문자열을 차례로 순회해요." ,
        """
        line = "apple banana cherry jyuno"
        words = div line " "
        console.writeline "단어 {1}개" (length words)
        for w words
            console.writeline "- {1} ({2}글자)" w (length w)
        end

        sum = 0
        for n (div "3,1,4,1,5,9,2,6" ",")
            sum = add sum (int n)
        end
        console.writeline "3,1,4,1,5,9,2,6 의 합: {1}" sum

        count = 0
        for ch "hello jyuno"
            if (equal ch "o")
                count = add count 1
            end
        end
        console.writeline "hello jyuno 에 o 는 {1}번" count
        """);

    public static readonly Example Compare = new(
        "compare" ,
        "비교와 논리 (1.3.2)" ,
        "less, greater 는 크기 비교(셋 이상이면 오름차순/내림차순 검사), and, or, not 은 논리 연산입니다. 인자가 모두 정수면 비트 연산이 돼요." ,
        """
        console.writeline "less 1 2       → {1}" (less 1 2)
        console.writeline "less 1 2 3 4   → {1}" (less 1 2 3 4)
        console.writeline "less 1 3 2     → {1}" (less 1 3 2)
        console.writeline "greater 3 2 1  → {1}" (greater 3 2 1)
        console.writeline "less 'apple' 'banana' → {1}" (less "apple" "banana")

        age = 17
        if (less 12 age 20)
            console.writeline "{1}살은 10대예요." age
        end
        if (or (less age 8) (greater age 64))
            console.writeline "요금 무료"
        else
            console.writeline "요금 1,500원"
        end
        if (not (equal age 20))
            console.writeline "20살이 아니에요."
        end

        console.writeline "and true false → {1}" (and true false)
        console.writeline "and 12 10      → {1} (비트 AND)" (and 12 10)
        console.writeline "or 12 10       → {1} (비트 OR)" (or 12 10)
        console.writeline "not 5          → {1} (비트 NOT)" (not 5)
        console.writeline "not (bool 0)   → {1}" (not (bool 0))
        """);

    public static readonly Example Bits = new(
        "bits" ,
        "비트 플래그 (1.3.2)" ,
        "정수에 and, or, not 을 쓰면 비트 연산이 됩니다. 권한 같은 플래그를 정수 하나에 담아 볼게요." ,
        """
        1 = READ
        2 = WRITE
        4 = EXEC

        func show
            param perm
            local text = ""
            for flag (array READ WRITE EXEC)
                if (and perm flag)
                    text = add text (text.at "rwx" (math.log2 flag))
                else
                    text = add text "-"
                end
            end
            return text
        endfunc

        perm = or READ EXEC
        console.writeline "처음 권한: {1} ({2})" (show perm) perm
        perm = or perm WRITE
        console.writeline "쓰기 추가: {1} ({2})" (show perm) perm
        perm = and perm (not EXEC)
        console.writeline "실행 제거: {1} ({2})" (show perm) perm
        console.writeline "쓰기 가능? {1}" (bool (and perm WRITE))
        """);

    public static readonly Example BubbleSort = new(
        "sort" ,
        "버블 정렬" ,
        "배열의 원소를 읽고(a i) 바꾸는(a i 값) 문법으로 정렬을 구현합니다. 입력 칸에 숫자를 바꿔 넣어 보세요." ,
        """
        a = list
        for x (div (console.readline) " ")
            a = add a (int x)
        end
        n = length a
        repeat n
            i = 0
            repeat (sub n 1)
                j = add i 1
                if (greater (a i) (a j))
                    t = a i
                    a i (a j)
                    a j t
                end
                i = j
            end
        end
        for x a
            console.write "{1} " x
        end
        console.writeline
        """ ,
        "29 3 71 14 58 6 42 -5");

    public static readonly Example Sieve = new(
        "sieve" ,
        "에라토스테네스의 체" ,
        "add 로 배열을 자기 자신과 이어붙이면 길이가 두 배가 됩니다. 이렇게 만든 배열로 100 이하의 소수를 구해요." ,
        """
        n = 100
        p = array true
        while (not (greater (length p) n))
            p = add p p
        end
        i = 2
        while (not (greater (mul i i) n))
            if (p i)
                j = mul i i
                while (not (greater j n))
                    p j false
                    j = add j i
                end
            end
            i = add i 1
        end
        primes = list
        i = 2
        repeat (sub n 1)
            if (p i)
                primes = add primes i
            end
            i = add i 1
        end
        console.writeline "{1} 이하의 소수 {2}개:" n (length primes)
        for x primes
            console.write "{1} " x
        end
        console.writeline
        """);

    public static readonly Example CollectionFunctions = new(
        "collection-functions" ,
        "정렬과 컬렉션 함수" ,
        "array.sort, array.distinct, array.sum 같은 컬렉션 함수로 배열/리스트를 다룹니다. sort/shuffle/push는 원래 배열/리스트를 바꿔요. (1.4.1~1.4.2)" ,
        """
        scores = list 70 95 80 95 60
        list.push scores 88
        console.writeline "점수: {1}" (list.join scores ", ")
        list.sort scores true
        console.writeline "내림차순: {1}" (list.join scores ", ")
        console.writeline "최고 {1}, 최저 {2}, 합계 {3}" (list.max scores) (list.min scores) (list.sum scores)
        console.writeline "중복 제거: {1}" (list.join (list.distinct scores) ", ")
        console.writeline "95점은 {1}명" (list.count scores 95)
        sorted = array.sort (array.range 10 0 -1)
        console.writeline "7의 위치: {1}" (array.binary_search sorted 7)
        dice = array.range 1 7
        array.shuffle dice
        console.writeline "섞은 주사위 눈: {1}" (array.join dice " ")
        console.writeline "주사위 한번: {1}" (math.random 1 7)
        """);

    public static readonly Example StringFunctions = new(
        "string-functions" ,
        "문자열 함수" ,
        "C#의 System.String 메서드를 옮긴 string.* 함수들입니다. 찾기와 비교는 대소문자를 구별해요. (1.4.2)" ,
        """
        line = "  Hello, Jyuno World!  "
        text = string.trim line
        console.writeline "[{1}]" text
        console.writeline (string.toupper text)
        console.writeline (string.replace text "World" "Playground")
        console.writeline "Jyuno 위치: {1}" (string.indexof text "Jyuno")
        console.writeline "Hello로 시작? {1}" (string.startswith text "Hello")
        console.writeline (string.substring text 7 5)
        words = string.split "banana apple cherry"
        array.sort words
        console.writeline (string.join " < " words)
        console.writeline (string.format "{0,-8}|{1,6:F2}|" "가격" 3.14159)
        console.writeline (string.padleft (string 42) 6 "0")
        console.writeline "A의 코드: {1}, 다음 글자: {2}" (string.charcode "A") (string.fromcharcode (add (string.charcode "A") 1))
        """);

    public static readonly Example Structs = new(
        "structs" ,
        "구조체 만들기" ,
        "struct ~ endstruct 사이의 param은 필드, func은 구조체 함수가 됩니다. 구조체 값은 대입할 때 복사되어 원래 값은 바뀌지 않아요. (1.5.0)" ,
        """
        struct person
            param name
            param rating
            func show
                console.writeline "{1} rating is {2}" name rating
            endfunc
            func promote
                param amount
                rating = add rating amount
            endfunc
        endstruct
        me = person "Jyunni" 2424
        me.show
        me.promote 76
        me.show
        copy = me
        copy.rating = 0
        me.show
        copy.show
        console.writeline (string copy)
        console.writeline "같은 값? {1}" (equal me copy)
        """);

    public static readonly Example Geometry = new(
        "struct-geometry" ,
        "구조체 안의 구조체" ,
        "필드에 구조체 값이 있으면 l.to.x처럼 이어서 읽고 쓸수 있어요. equal과 list.count는 필드끼리 비교합니다. (1.5.0)" ,
        """
        struct point
            param x
            param y
        endstruct
        struct line
            param from
            param to
            func size
                dx = sub to.x from.x
                dy = sub to.y from.y
                return (math.pow (add (mul dx dx) (mul dy dy)) 0.5)
            endfunc
        endstruct
        l = line (point 0 0) (point 3 4)
        console.writeline "시작점 x: {1}" l.from.x
        console.writeline "길이: {1}" (l.size)
        l.to.x = 6
        l.to.y = 8
        console.writeline "길이: {1}" (l.size)
        console.writeline (string l)
        points = list (point 1 2) (point 3 4) (point 1 2)
        console.writeline "(1, 2)는 {1}개" (list.count points (point 1 2))
        """);

    public static readonly Example Operators = new(
        "operators" ,
        "연산자" ,
        "C#과 같은 우선순위의 연산자를 쓸수 있어요. &&, ||, ??, ?:는 필요한 쪽만 계산하고, x += 1 같은 복합 대입도 됩니다. 함수 호출이 연산자보다 먼저 묶이므로, 함수의 인자로 넘길 식은 괄호로 감싸세요. (1.6.0)" ,
        """
        // 1.6.0부터 C 계열 연산자를 쓸수 있어요 (// 뒤는 주석)
        a = 17
        b = 5
        console.writeline "a + b * 2 = {1}" (a + b * 2)
        console.writeline "(a + b) * 2 = {1}" ((a + b) * 2)
        console.writeline "a % b == 2 → {1}" (a % b == 2)
        console.writeline "a >= 10 && b < 3 → {1}" (a >= 10 && b < 3)
        console.writeline "1 << 10 = {1}, 6 ^ 3 = {2}" (1 << 10) (6 ^ 3)

        score = 72
        console.writeline (score >= 60 ? "합격" : "불합격")
        nickname = null
        console.writeline "이름: {1}" (nickname ?? "이름 없음")

        // 함수 호출이 연산자보다 먼저 묶여요: length l은 (length l)
        l = list 3 1 -4 1
        i = 0
        while i < length l && (l i) > 0
            i += 1
        end
        console.writeline "처음 나온 음수의 위치(0부터): {1}" i

        total = 0
        for x array.range 5
            total += x * x
        end
        console.writeline "0~4의 제곱의 합: {1}" total
        """);

    public static readonly Example StructOperators = new(
        "struct-operators" ,
        "구조체의 연산자 다시 정의" ,
        "구조체 안에서 func +처럼 연산자 함수를 만들면 그 구조체 값끼리 연산자를 쓸수 있어요. ==와 <만 정의해도 !=, >, <=, >=와 array.sort, array.contains가 따라와요. (1.6.0)" ,
        """
        struct vec
            param x
            param y
            func +
                param other
                return vec (x + other.x) (y + other.y)
            endfunc
            func *
                param k
                return vec (x * k) (y * k)
            endfunc
            func ==
                param other
                if null == other
                    return false
                end
                return x == other.x && y == other.y
            endfunc
            // 길이(의 제곱)로 비교: <만 정의해도 >, <=, >=를 쓸수 있어요
            func <
                param other
                return x * x + y * y < other.x * other.x + other.y * other.y
            endfunc
        endstruct

        a = vec 1 2
        b = vec 3 -1
        console.writeline (string (a + b))
        console.writeline (string (a * 3))
        console.writeline "a == vec 1 2 → {1}" (a == vec 1 2)
        console.writeline "a != b → {1}" (a != b)
        console.writeline "a < b → {1}, a >= b → {2}" (a < b) (a >= b)
        vs = array (vec 5 5) a b
        array.sort vs
        for v vs
            console.writeline (string v)
        end
        console.writeline "a가 있나요? {1}" (array.contains vs (vec 1 2))
        """);

    public static readonly Example DateTimes = new(
        "datetime" ,
        "날짜와 시각 (datetime)" ,
        "datetime으로 날짜와 시각을 만들고 계산합니다. (1.9.0) 값은 바뀌지 않고 adddays, addyears 같은 함수가 새 값을 돌려줘요. 두 datetime을 빼면 timespan이 나옵니다. 이 사이트의 C# 인터프리터는 시간대 정보를 받지 않아서 datetime.now가 UTC예요. (Native JS는 브라우저의 시간대)" ,
        """
        now = datetime.now
        console.writeline "지금: {1}" (now.tostring 'yyyy-MM-dd HH:mm:ss')
        console.writeline "오늘은 {1}" (now.tostring 'dddd')
        christmas = datetime now.year 12 25
        if christmas < (now.date)
            christmas = christmas.addyears 1
        end
        left = christmas - datetime.today
        console.writeline "크리스마스까지 {1}일" left.days
        birthday = datetime 2000 2 29
        for age (array 1 4 24)
            day = birthday.addyears age
            console.writeline "{1}살 생일: {2}" age (day.tostring 'yyyy-MM-dd ddd')
        end
        console.writeline "2028년은 윤년? {1}" (datetime.isleapyear 2028)
        """);

    public static readonly Example TimeSpans = new(
        "timespan" ,
        "시간 간격과 문자열 읽기" ,
        "timespan은 시간 간격입니다. (1.9.0) 숫자를 곱하고 나눌수 있고, tostring에 C#의 형식 문자열을 넣을수 있어요. datetime.parse는 문자열을 날짜로 읽습니다." ,
        """
        lap = timespan 0 1 30
        total = lap * 3 + (timespan.fromseconds 45.5)
        console.writeline "합계: {1}" total
        console.writeline "분으로: {1}" total.totalminutes
        console.writeline "형식: {1}" (total.tostring 'mm\\:ss\\.f')
        start = datetime 2026 11 29 9 0 0
        gap = timespan.fromminutes 45
        repeat 4
            finish = start + gap
            console.writeline "회의 {1} ~ {2}" (start.tostring 'HH:mm') (finish.tostring 'HH:mm')
            start = finish + (timespan 0 10 0)
        end
        d = datetime.parse '2026-11-29T10:00:00Z'
        console.writeline "{1} ({2})" d d.kind
        e = datetime.tryparse '29/11/2026' 'dd/MM/yyyy'
        console.writeline "형식으로 읽기: {1}" (e.tostring 'D')
        console.writeline "읽을수 없으면 null: {1}" ((datetime.tryparse 'not a date') == null)
        try
            x = datetime.parse '2026-02-30'
        catch err
            console.writeline err
        tried
        """);

    public static readonly Example FunctionValues = new(
        "funcvalue" ,
        "함수 값과 클로저" ,
        "함수 이름을 인자 자리에 쓰면 호출하지 않고 함수 값으로 넘어가요. (1.10.0) 식 맨 앞에서 값이 필요하면 @이름으로 씁니다. 함수 안에서 만든 함수는 만든 곳의 변수를 붙잡는 클로저예요." ,
        """
        func twice
            param n
            return n * 2
        endfunc
        func apply
            param fn
            param v
            return fn v
        endfunc
        console.writeline "apply twice 21 → {1}" (apply twice 21)
        f = @twice
        console.writeline "f 5 → {1}, f는 {2}" (f 5) (string @f)

        func make_adder
            param n
            func add_n
                param x
                return x + n
            endfunc
            return @add_n
        endfunc
        add10 = make_adder 10
        add100 = make_adder 100
        console.writeline "add10 1 → {1}, add100 1 → {2}" (add10 1) (add100 1)

        func make_counter
            count = 0
            func next
                count += 1
                return count
            endfunc
            return @next
        endfunc
        tick = make_counter
        repeat 3
            console.writeline "tick → {1}" (tick)
        end
        """);

    public static readonly Example SortMapFilter = new(
        "mapfilter" ,
        "정렬 기준, map, filter" ,
        "array.sort와 list.sort에 비교 함수를 넘기면 그 기준으로 정렬해요. (1.10.0) map은 원소마다 함수를 부른 결과로, filter는 함수가 참인 원소만으로 새 배열/리스트를 만듭니다. 같은 점수는 원래 순서를 지켜요." ,
        """
        struct player
            param name
            param score
        endstruct
        players = list (player "Jyunni" 2424) (player "Aria" 3100) (player "Bo" 1800) (player "Cid" 3100)

        func by_score
            param a
            param b
            return b.score - a.score
        endfunc
        list.sort players by_score
        for p players
            console.writeline "{1,-7} {2}" p.name p.score
        end

        func name_of
            param p
            return p.name
        endfunc
        func top
            param p
            return p.score >= 2400
        endfunc
        console.writeline (list.map players name_of)
        console.writeline "2400점 이상: {1}" (list.join (list.map (list.filter players top) name_of) ", ")

        words = array "banana" "kiwi" "apple"
        console.writeline (array.sort words string.compare)
        console.writeline (array.map words length)
        """);

    public static readonly IReadOnlyList<(string Group, Example[] Items)> Groups = new[] {
        ("기초", new[] { Hello, Arithmetic, Constants, Input }),
        ("흐름 제어", new[] { Gugudan, FizzBuzz, Goto, Stars }),
        ("함수", new[] { Functions, Math }),
        ("함수 값 (NEW)", new[] { FunctionValues, SortMapFilter }),
        ("배열과 문자열", new[] { Arrays, Split, BubbleSort, Sieve }),
        ("시간 제한과 예외 처리", new[] { TryCatch, Ttl }),
        ("날짜와 시간", new[] { DateTimes, TimeSpans }),
        ("파일", new[] { Files }),
        ("연산자", new[] { Operators, StructOperators }),
        ("구조체", new[] { Structs, Geometry }),
        ("컬렉션과 문자열 함수", new[] { CollectionFunctions, StringFunctions }),
        ("비교와 논리", new[] { Compare, Bits }),
        ("호스트와 보안", new[] { Host, Sandbox, Infinite, MemoryLimit }),
    };

    public static IEnumerable<Example> All => Groups.SelectMany(g => g.Items);

    public static Example? Find(string? id) => All.FirstOrDefault(e => e.Id == id);
}
