// #define TEST_ENV
#define PROD_ENV

using System.Collections;
using System.Data;
using System.Diagnostics.Contracts;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml.Serialization;
using MyUtil;
using MyClass;
using Mysystem.MySubSystem;
using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Reflection.Metadata.Ecma335;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using Accessibility;
using System.CodeDom;
using System.Windows.Automation;
using System.Drawing;
using System.Numerics;
using System.Diagnostics.Metrics;
using System.Xml.Schema;
using System.Text.RegularExpressions;

namespace CSStudy;

class MyBase { }
class MyClass : MyBase { }
delegate int Calc(int a, int b);
delegate void Printer(string s);

public static class ExClass
{
    public static string ToChangeCase(this String str)
    {
        StringBuilder sb = new StringBuilder();
        foreach (var ch in str)
        {
            if (ch >= 'A' && ch <= 'Z')
                sb.Append(((char)'a' + ch - 'A'));
            else if (ch >= 'a' && ch <= 'z')
                sb.Append((char)('A' + ch - 'a'));
            else
                sb.Append(ch);
        }
        return sb.ToString();
    }
    public static bool Found(this String str, char ch)
    {
        int position = str.IndexOf(ch);
        return position >= 0;
    }
}
class Program
{
    static void Main(string[] args)
    {
        string text = "사과 3개, 바나나 12개";
        bool hasNumber = Regex.IsMatch(text, @"\d+");

        Match m = Regex.Match(text, @"\d+");
        if (m.Success)
        {
            Console.WriteLine($"{m.Value} 위치 : {m.Index}");
        }

        foreach (Match item in Regex.Matches(text, @"\d+"))
        {
            Console.WriteLine(item.Value);
        }

        string replaced = Regex.Replace(text, @"\d+", "N");
        Console.WriteLine(replaced);

        string[] parts = Regex.Split("a, b;c", @"[,;]\s*");
        Util.PrintArray(parts);

        // . : 아무 문자 하나
        // \d, \w, \s : 숫자, 문자/숫자, 공백
        // [abc], / [^abc] : a, b, c 중 하나 / 그외
        // [가-힣] : 완성형 한글의 한 글자
        // * / + / ? : 0번 이상 / 1번 이상 / 0 or 1
        // {3} / {2,4} : 정확히 3번 / 2~4번
        // ^ / $ : 문자열의 시작 / 끝

        Match data = Regex.Match("2026-12-14", @"(?<year>\d{4})-(?<month>\d{2})-(?<day>\d{2})");
        if (data.Success)
        {
            Console.WriteLine(data.Groups["year"].Value);
            Console.WriteLine(data.Groups["month"].Value);
            Console.WriteLine(data.Groups["day"].Value);
        }

        Regex ThreeDigits = new Regex(@"^[0-9]{3}");
        bool ok = ThreeDigits.IsMatch("427");
        bool ok2 = ThreeDigits.IsMatch("a6b3");
    }
    void fileSample()
    {
        string datafile = @"C:\Temp\utf7.bin";
        FileStream fw = File.Open(datafile, FileMode.Create);
        using (BinaryWriter wr = new BinaryWriter(fw, Encoding.UTF7))
        {
            wr.Write("안녕하세요");
            wr.Write("한");
        }
        var fr = File.Open(datafile, FileMode.Open);
        using (BinaryReader rdr = new BinaryReader(fr))
        {
            string s = rdr.ReadString();
            char c = rdr.ReadChar();

            Console.WriteLine($"{s},{c}");
        }

        byte[] bytes = File.ReadAllBytes(@"C\Temp\utf7.bin");
        File.WriteAllBytes(@"C\Temp\utf7.bin", bytes);

        using (FileStream fs = new FileStream(@"C:\Temp\source.png", FileMode.Open))
        {
            int size = (int)fs.Length;
            byte[] buff = new byte[size];

            // 이미지를 10번에 걸쳐 나누어 읽음
            for (int i = 0; i < 10; i++)
            {
                int n = fs.Read(buff, 0, size / 10);
                //....
                Console.WriteLine(n);
            }
        }

    }
    static void BinaryReaderSample()
    {
        using (BinaryReader rdr = new BinaryReader(File.Open(@"C:\Temp\data.bin", FileMode.Open)))
        {
            bool b = rdr.ReadBoolean();
            int i = rdr.ReadInt32();
            decimal d = rdr.ReadDecimal();
            byte by = rdr.ReadByte();
            byte[] bytes = rdr.ReadBytes(3); // 3바이트 읽기
            string s = rdr.ReadString();

            Console.WriteLine("{0},{1},{2}", b, i, s);
        }
    }
    static void BinaryWriterSameple()
    {
        bool b = true;
        int i = 101;
        decimal d = 1024.05M;
        byte by = 0xA0;
        byte[] bytes = { 0xFF, 0x32, 0x11 };
        string s = "Hello";

        FileStream fs = File.Open(@"C:\Temp\data.bin", FileMode.Create);

        using (BinaryWriter wr = new BinaryWriter(fs))
        {
            wr.Write(b);  // bool 
            wr.Write(i);  // 정수
            wr.Write(d);  // decimal
            wr.Write(by); // byte
            wr.Write(bytes); // bytes
            wr.Write(s);  // 문자열 (UTF8)
        }
    }
    static void StreamReaderSample()
    {
        string line;

        using (StreamReader rdr = new StreamReader(@"C:\Temp\data.txt"))
        {
            while ((line = rdr.ReadLine()) != null)
            {
                Console.WriteLine(line);
            }
        }

        using (StreamReader rdr = new StreamReader(@"C:\Temp\data.txt"))
        {
            int ch = rdr.Read();
            Console.Write(ch);

            char[] buffer = new char[10];
            int readCount = rdr.Read(buffer, 0, 10);
            Console.WriteLine(buffer);
        }

        using (StreamWriter wr = new StreamWriter(@"C:\Temp\data.txt"))
        {
            wr.WriteLine("Line 1");
            wr.WriteLine("Line 2");

            decimal val = 1024.10M;
            wr.WriteLine(val);

            char[] array = new char[5] { 'A', 'B', 'C', 'D', 'E' };
            wr.WriteLine(array);
        }

        string data = File.ReadAllText(@"C:\Temp\data.txt");
        Console.WriteLine(data);

        string[] allLines = File.ReadAllLines(@"C:\Temp\data.txt");

        IEnumerable<string> lines = File.ReadLines(@"C:\Temp\data.txt");
        foreach (string i in lines)
        {
            Console.WriteLine(i);
        }

        File.WriteAllText("data.out", data);

        string[] arrStr = { "I", "am", "a", "boy" };
        File.WriteAllLines("data.out", arrStr);

        File.AppendAllText("data.out", data);

        File.AppendAllLines("data.out", allLines);
    }
    static void AtSample()
    {
        string filename = "C:\\ncs2609CSStudy\\Util.cs";
        string filename2 = @"C:\ncs2609CSStudy\Util.cs";

        string code = @"
        public string ReadFile(string filename) 
        {
            if (!string.IsNullOrEmpty(filename))
            {
                return File.ReadAllText(filename);
            }
            return string.Empty;
        }";
        Console.WriteLine(code);

        string name = "민수";
        int score = 90;
        string result = $@"
        이름 : {name}
        점수 : {score}
        경로 : C:\Data\{name}.txt";
        Console.WriteLine(result);
    }
    static void TupleSample()
    {
        var list = new List<int> { 1, 2, 3, 4, 5 };
        var r = Calculate(list);

        Console.WriteLine($"{r.count}, {r.sum}, {r.average}");
        Console.WriteLine($"{r.Item1}, {r.Item2}, {r.Item3}");
        r.Item1 = 213;

        // (int count, int sum, double avg) = Calculate(list);
        var (count, sum, avg) = Calculate(list);


        int cc, ss;
        double aa;
        (cc, ss, aa) = Calculate(list);
        (cc, ss, _) = Calculate(list);

        (string name, int age) person = ("홍길동", 16);
        person.Item1 = "aaa"; // 변경 가능

        int a = 1, b = 2;
        (a, b) = (b, a); // 값 바꾸기도 가능

    }

    static (int count, int sum, double average) Calculate(List<int> list)
    {
        int cnt = 0, sum = 0;
        double avg = 0;

        cnt = list.Count();
        sum = list.Sum();
        avg = list.Average(); // avg = sum / cnt;

        return (cnt, sum, avg);
    }
    static void OutSample()
    {
        int a, b;
        // GetXY(out int a, out int b);
        // GetXY(out var a, out var b);
        // Console.WriteLine($"{a},{b}");
        // int c;
        // Console.WriteLine($"{c}");

        int d = 5;
        AddTen(ref d);
        Console.WriteLine(d);
        MakeTen(out var e);
        Console.WriteLine(e);

        GetXY(out var f, out var g);
        a = f + g;
        GetXY(out var h, out var _);
        Console.WriteLine(h);

        // int number;
        // bool success = int.TryParse("a123", out number);
        bool success = int.TryParse("a123", out int number);
        string input = "123";
        if (int.TryParse(input, out var result))
        {
            Console.WriteLine(result);
        }

        if (int.TryParse(input, out _))
        {
            Console.WriteLine("숫자 입니다");
        }
        else
        {
            Console.WriteLine("숫자가 아닙니다");
        }

        Console.Write("숫자를 입력하세요");
        string inp = Console.ReadLine();
        if (!int.TryParse(inp, out _))
        {
            Console.WriteLine("숫자만 입력하세요");
        }

        Divide(17, 5, out var qq, out _);
        Console.WriteLine($"몫 : {qq}");
        Divide(17, 5, out _, out var rr);
        Console.WriteLine($"나머지 : {rr}");
    }
    static void Divide(int a, int b, out int q, out int r)
    {
        q = a / b;
        r = a % b;
    }
    static void MakeTen(out int n)
    {
        n = 10;
    }
    static void AddTen(ref int n)
    {
        n = n + 10;
    }
    static void GetXY(out int x, out int y)
    {
        x = 10;
        y = 20;
    }
    static void NullSample()
    {
        int? cnt;
        // if (rows == null)
        // {
        //     cnt = null;
        // }
        // else
        // {
        //     cnt = rows.Count;
        // }
        // int? cnt = rows?.Count;

        // Customer c = custormer?[0];
        // int? age = customer?[0]?.Age;

        // int cnt2 = rows?.Count ?? 0;

        List<int> list = null;
        if (list == null)
        {
            list = new List<int>();
        }
        list.Add(1);

        int? a = null;
        int b = a ?? 1;
        a ??= 100;
    }
    static List<int> AddData(List<int> list, int? a, int? b)
    {
        return list;
    }
    int height, width;
    // public int Area
    // {
    //     get { return height * width;  }
    // }
    public int Area => height * width;
    // public Point Move(int x, int y)
    // {
    //     return new Point(x * 2, y * 2);
    // }
    public Point Move(int x, int y) => new Point(x * 2, y * 2);
    // public void Print()
    // {
    //     Console.Write("asdf");
    // }
    // public static Complex operator +(Complex a, Complex b)
    // {
    //     return a.Add(b);
    // }
    public void Print() => Console.WriteLine("asdf");
    static void DynamicSample()
    {
        dynamic v = 1;
        Console.WriteLine(v.GetType());
        v = "abc";
        Console.WriteLine(v.GetType());

        object o = 10;
        // o = o + 20;
        o = (int)o + 20;

        dynamic d = 10;
        d += 20;

        Dclass1 dc1 = new();
        dc1.Run();
    }
    delegate bool Check(int n);
    static bool IsEven(int n) { return n % 2 == 0; }

    static void partialSample()
    {
        Pclass pc = new();
        pc.Get(1);
        Pstruct ps = new(100, "Kim");
        Pclass2 ps2 = new();
        ps2.Run();
    }

    void Sample()
    {
        var t = new { Name = "Kim", Age = 20 };
        string s = t.Name;
        int a = t.Age;
    }
    static void ExtensionMethodSample()
    {
        string s = "This is a Test";
        string s2 = s.ToChangeCase();

        bool found = s.Found('z');
        Console.WriteLine($"{2},{found}");
    }
    void RunTest()
    {
        var v = new[]
        {
            new { Name = "Lee", Age = 23, Phone = "02-2345-1234" },
            new { Name = "Kim", Age = 32, Phone = "02-2345-1234" },
            new { Name = "Park", Age = 45, Phone = "02-2345-1234" }
        };

        var list = v.Where(p => p.Age >= 30).Select(p => new { p.Name, p.Age });
        foreach (var item in list)
        {
            Console.WriteLine(item.Name);
        }
    }
    void ActionFuncSample()
    {
        // Action
        Action a = () => Console.WriteLine("asdf");
        Action<string> p = s => Console.WriteLine(s);

        // Func
        Func<int, int> f = n => n * 2;
        // Predicate
        Predicate<int> p2 = n => n > 0;
    }

    static void LamdaSample()
    {
        Check c1 = IsEven;
        Check c2 = delegate (int n) { return n % 2 == 0; };
        Check c3 = n => n % 2 == 0;
        // Calc cadd = new Calc(Add);
        Calc cadd = Add;

        // 무명 메서드
        // Calc cmin = (Calc) delegate (int i1, int i2) { return i1 - i2; };
        Calc cmin = delegate (int i1, int i2) { return i1 - i2; };
        Calc cmul = delegate (int i1, int i2) { return i1 * i2; };

        // 람다식 사용
        Calc cmin2 = (i1, i2) => { return i1 - i2; };

        int ia = cadd(10, 5);
        int ib = cmin(10, 5);
        int ic = cmul(10, 5);
    }
    void delegatemSample3()
    {
        Calc calc = Add;
        Console.WriteLine(calc(3, 4));
        calc = Multiply;
        Console.WriteLine(calc(3, 4));

        Printer P = PrintNormal;
        P += PrintLoud;

    }
    static int Add(int a, int b) { return a + b; }
    static int Multiply(int a, int b) { return a * b; }
    static void PrintNormal(string m1) { Console.WriteLine(m1); }
    static void PrintLoud(string m2) { Console.WriteLine(m2.ToUpper()); }
    static void Greet(string msg, Printer printer)
    {
        Console.WriteLine("HI" + msg);
    }
    static MyArea area;
    double sum = 0d;
    DateTime time;
    bool? selected;

    static void DelegateSample2()
    {
        area = new MyArea();
        // 이벤트 가입(구독)
        area.MyClick += Area_Click;
        area.MyClick += AfterClick;
        // area.MyClick = Area_Click;
        // 이벤트 탈퇴(해지)
        area.MyClick -= Area_Click;
        area.ShowDialog();

        area.MyClick += Anything;
        area.MyClick -= Anything;

    }

    static void Area_Click(object sender)
    {
        area.Text += "MyArea 클릭";
        area.label.Text += "클립!";
    }
    static void AfterClick(object seder)
    {
        area.Text += "AfterClick";
        area.label.Text += "이것도 클릭!";
    }
    static void Anything(object s)
    {

    }
    void RunSort()
    {
        int[] a = [5, 53, 3, 7, 1];
        // 오름차순
        Util.CompareDelegate comA = AscendingCompere;
        Util.Sort(a, comA);

        // 내림차순
        Util.CompareDelegate comD = DescendingCompare;
        Util.Sort(a, comD);
    }
    // CompareDelegare와 동일한 Property
    int AscendingCompere(int i1, int i2)
    {
        if (i1 == i2) return 0;
        return (i2 - i1) > 0 ? 1 : -1;
    }
    int DescendingCompare(int i1, int i2)
    {
        if (i1 == i2) return 0;
        return (i1 - i2) > 0 ? 1 : -1;
    }
    void DelegteSample()
    {
        // Program p = new();
        // p.Test();
        new Program().Test();
    }
    delegate int MyDelegate(string s);

    void Test()
    {
        // 델리게이트 객체 생성
        MyDelegate m = new MyDelegate(StringToInt);
        // 델리케이트 객체를 메서드 전달
        Run(m);
    }

    // 델리게이트 대상이 되는 메서드
    int StringToInt(string s)
    {
        return int.Parse(s);
    }
    // 델리게이트를 전달 받는 메서드
    void Run(MyDelegate m)
    {
        // 델리게이트로부터 메서드 실행
        // int i = m.Ivoke("1123");
        int i = m("123");
    }
    static void GenricSample()
    {
        // Genric의 지정 문자의 경우 직접 사용할때 그 형태가 결정이 된다.

        int x = 3;
        int y = 4;
        float fx = 3.0f;
        float fy = 4.2f;
        Util.Swap(ref fx, ref fy);

        List<int> list1 = new();
        List<float> list = new();

        MyStack<int> numberStack = new();
        MyStack<string> nameStack = new();

        numberStack.Push(100);
        int num = numberStack.Pop();

        nameStack.Push("김철수");
        string str = nameStack.Pop();
    }

    static void StaticSample()
    {
        string str = MyUtility.Convert(123);
        int i = MyUtility.ConvertBack(str);
    }
    public void Test(object obj)
    {
        MyBase a = obj as MyBase;
        bool ok = obj is MyBase;
        MyBase b = (MyBase)obj;
    }
    static void PropertySample()
    {
        Player p = new();
        p.Name = "철수";
        p.Score = -100;

        Console.WriteLine(p.Name);
        p.Something();
    }
    static void IndexerSampler()
    {
        Scores s = new();
        s.Data[0] = 10;
        s[0] = 100;
        Console.WriteLine(s.Data[0]);
        Console.WriteLine(s[0]);

        Phonebook book = new();
        book["철수"] = "010-1234-5678";
        Console.WriteLine(book["철수"]);

        Board b = new();
        b[1, 2] = 5;
    }

    static void PreProcess()
    {
        bool verbose = false;
#if (TEST_ENV)
        Console.WriteLine("테스트 환경");
        verbose = true;
#else
        Console.WriteLine("프로덕션 환경");
#endif
        if (verbose)
        {
            //
        }
    }

    static void EnentSample()
    {
        MyButton btn = new();
        btn.Click += new EventHandler(btn_Click);
        btn.Text = "Run";
    }
    static void btn_Click(object sender, EventArgs e)
    {
        Console.WriteLine("버튼 클릭");
    }
    static void MethodParam()
    {
        int ret = Calc(1, 2);
    }

    static int Calc(int a, int b, string calcType = "+")
    {
        switch (calcType)
        {
            case "+": return a + b;
            case "-": return a - b;
            case "*": return a * b;
            case "/": return a / b;
            default: throw new ArithmeticException();
        }
    }
    static void NamedParametor()
    {
        Method1("홍길동", 18, 95);
        Method1(name: "홍길순", age: 19, score: 95);
        Method1(score: 30, age: 30, name: "아무개");
    }
    static void Method1(string name, int age, int score)
    {
        // Console.WriteLine("이름 : {0}({1}), {2}", name, age, score);
        Console.WriteLine($"이름 : {name}({age}), {score}");
    }

    static void SwapSample()
    {
        int a = 10, b = 5;
        Util.Swap(ref a, ref b);
        Console.WriteLine($"a = {a}, b = {b}");
    }
    static bool GetData(int a, int b, out int c, out int d) // out은 내부 초기화
    {
        c = a + b;
        d = a - b;
        return true;
    }

    static double GetData(ref int a, ref double b) // ref는 초기화가 필요
    {
        return ++a * ++b;
    }
    static void PassByValue()
    {
        // Program p = new Program();
        Program P = new();

        int val = 100;
        // P.Calculate(ref val);
        Console.WriteLine($"val = {val}");
    }
    static void ArrayLength()
    {
        // int[] arr = new int[10]{0, 1, 2, 3, 4, 5, 6, 7, 8, 9};
        // int[] arr = new int[]{0, 1, 2, 3, 4, 5, 6, 7, 8, 9};
        // int[] arr = {0, 1, 2, 3, 4, 5, 6, 7, 8, 9};
        // int[] arr = [0, 1, 2, 3, 4, 5, 6, 7, 8, 9];
        // Range range = 0..4;
        // int[] arr = [..9];
        // int[] arr3 = arr[range];
        // int aaa = arr3[idx];
        // Console.WriteLine(aaa);

        // string str = "Hello World!";
        // string s1 = str[..5]; // Hello
        // string s2 = str[7..]; // World
        // string s3 = str[^5..]; // World
        // string s4 = str.Substring(0, 5); // Hello
        // Console.WriteLine(s4);
    }
    public void CheckInput(int? i, double? d, DateTime? time, bool? selected)
    {
        if (i.HasValue && d.HasValue)
        {
            this.sum = (double)i.Value + (double)d.Value;
        }

        if (!time.HasValue)
        {
            throw new ArgumentException();
        }
        else
            this.time = time.Value;

        if (selected == false)
            this.selected = selected ?? false;
    }
    static void NullableSample()
    {
        int? i = null;
        bool? b = null;

        int?[] a = new int?[100];
        if (i == null) b = true;

        string str = null;
    }
    static void ClassStudy()
    {
        // MyCustomer mc = new MyCustomer(); 
        // mc.Name = "아무개";
        // mc.Age = 25;
        // mc.isMen = false;
        // string str = mc.GetCustomerData();
        // Console.WriteLine(str);

        // MyCustomer mc2 = new MyCustomer("홍길동", 20, true);
        // Console.WriteLine(mc2.GetCustomerData());

        // MyCustomer mc3 = new MyCustomer("홍길순", 18, false);
        // Console.WriteLine(mc3.GetCustomerData());

        // MyCustomer[] mcArr = new MyCustomer[3];
        // mcArr[0] = new MyCustomer();
        // mcArr[0].Name = "아무개";
        // mcArr[0].Age = 25;
        // mcArr[0].isMen = false;
        // mcArr[1] = new MyCustomer("홍길동", 20, true);
        // mcArr[2] = new MyCustomer("홍길순", 18, false);

        Class2 cs2 = new Class2(0);
        Class2 cs22 = new(1);
        var cs23 = new Class2(1);
        // var cs24 = new();

        Class1 cs11 = new();
        cs11.Calculate(1, 2);

        List<int> list1 = new List<int>();
        List<int> list2 = new();
        List<int> list3 = [];
        var list4 = new List<int>();
        // var list4 = new();

        int[] arr = new int[] { };
        var arr1 = new int[] { };
        var arr2 = Array.Empty<int>();
    }
    static void MakeLotto()
    {
        Random random = new Random();
        // List<int> lotto = new List<int>();
        HashSet<int> lotto = new HashSet<int>();

        DateTime now = DateTime.Now;

        // 오늘부터 다가오는 토요일까지 남은 일수
        int daysUntilSaturday = ((int)DayOfWeek.Saturday - (int)now.DayOfWeek + 7) % 7;

        DateTime drawDate = now.Date.AddDays(daysUntilSaturday);

        while (lotto.Count < 6)
        {
            lotto.Add(random.Next(1, 46));
        }

        int[] arr = lotto.ToArray();
        Array.Sort(arr);

        Console.WriteLine($"{drawDate:yyyy년 M월 d일} 토요일 추첨 예정 번호");
        Util.PrintArray(arr);

    }
    // 구조체(struct)
    struct Mypoint
    {
        public int X;
        public int Y;

        public Mypoint(int x, int y)
        {
            this.X = x;
            this.Y = y;
        }

        public override string ToString()
        {
            return string.Format("({0}, {1})", X, Y);
        }
    }
    static void TryCatchSample()
    {
        try
        {
            ExceptionSample(0);
        }
        catch (DivideByZeroException e)
        {
            Console.WriteLine("예외 발생 : {0}", e.Message);
            // throw e;
        }
        catch (IndexOutOfRangeException e)
        {
            Console.WriteLine("인덳 버위 벗어남");
            throw e;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
        finally
        {
            Console.WriteLine("무조건 실행 됨");
        }
    }
    static void ExceptionSample(int a)
    {
        Console.WriteLine("start Sample...");
        int sum = 100 / a;
        int[] arr = [0, 1, 2];
        arr[a] = 6;
        Console.WriteLine("end Sample...");
    }
    static readonly DateTime StartTime = DateTime.Now;
    static void ConstSample()
    {
        const int CSI = 1;
        const float PI = 3.1415f;

        Console.WriteLine(PI);
        Console.WriteLine(Math.PI);
        Console.WriteLine(StartTime);
    }
    static IEnumerable<int> Getnumber()
    {
        yield return 10;
        yield return 20;
        yield return 30;
    }

    static int SampleMethod()
    {
        return 0;
    }
    static void RepeatSample()
    {
        // for (int i = 0; i < 100; i++)
        // {
        //     if (i % 2 == 0) continue;
        //     Console.WriteLine(i);
        //     if (i >= 10) break;
        // }

        // string[] array = ["AB", "CD", "EF"];
        // foreach (string s in array)
        // {
        //     Console.WriteLine("string : {0}", s);
        //     foreach (char c in s)
        //     {
        //         Console.WriteLine("char : {0}", c);
        //     }
        // }

        // // foreach
        // foreach (var item in array)
        // {

        // }

        // int a = 0, aa = 1;
        // var b = 0; // , bb = 1;

        // // Dictionary<int, char> dic = new Dictionary<int, char>();
        // var dic = new Dictionary<int, char>();
        // dic.Add(3, 'a');
        // dic.Add(5, 'z');
        // foreach (var key in dic)
        // {
        //     Console.WriteLine("key : {0}, value : {1}", key.Key, key.Value);
        // }

        // string[,,] arr = {
        //     {{"1", "2"}, {"11", "22"}},
        //     {{"3", "4"}, {"33", "44"}}
        // };

        // for (int i = 0; i < arr.GetLength(0); i++)
        // {
        //     for (int j = 0; j < arr.GetLength(1); j++)
        //     {
        //         for (int k = 0; k < arr.GetLength(2); k++)
        //         {
        //             Console.WriteLine(arr[i, j, k]);
        //         }
        //     }
        // }

        // foreach (var item in arr)
        // {
        //     Console.WriteLine(item[0]);
        // } 

        int i2 = 1;
        // while (i2 <= 10)
        // {
        //     Console.WriteLine(i2);
        //     i2++;
        // }
        // i2 = 10;
        // while (i2 < 10)
        // {
        //     Console.WriteLine(i2);
        //     i2++;
        // }

        // List<char> keyList = new List<char>();
        var keyList = new List<char>();
        ConsoleKeyInfo key;
        do
        {
            key = Console.ReadKey();
            keyList.Add(key.KeyChar);
        } while (key.Key != ConsoleKey.Q);
        Console.WriteLine();
        foreach (var item in keyList)
        {
            Console.Write(item);
        }

    }

    static void SwitchSample()
    {
        // int a = -11;
        // int val = 0;

        // if (a >= 0)
        // {
        //     val = a;
        // }
        // else
        // {
        //     val = -a;
        // }
        // val = (a > 0) ? a : -a;

        string category = "사과";
        int price = 0;

        // switch (category)
        // {
        //     case "사과":
        //         price = 1000;
        //         break;
        //     case "딸기":
        //         price = 1100;
        //         break;
        //     case "포도":
        //         price = 900;
        //         break;
        //     case "키위":
        //         price = 1200;
        //         break;
        //     default:
        //         price = 0;
        //         break;
        // }
        // if (category == "사과" && category == "키위")
        // {
        //     price = 1000;
        // }
        // else if (category == "딸기")
        // {
        //     price = 1100;
        // }
        // else if (category == "포도")
        // {
        //     price = 900;
        // }
        // else if (category == "키위")
        // {
        //     price = 1200;
        // }
        price = category switch
        {
            "딸기" => 1100,
            "포도" => 900,
            "사과" or "키위" => 1000,
            _ => 0
        };
        Console.WriteLine("price : {0}", price);
    }
    static void OperatorSample()
    {
        int a = (1 + 2 - 3) * 4 / 5 % 6;
        a += 3; // a = a + 3;
        a = 10;

        Console.WriteLine(a);
        Console.WriteLine(a++);
        Console.WriteLine(--a);

        byte bb = 7;
        Console.WriteLine(bb);
        byte c1 = 3, c2 = 4;
        byte cc = (byte)((bb & 3) | 4);
        Console.WriteLine(cc);
        // int val = (a > b) ? a : b;

        int? i = null;
        i = i ?? 0;
        // Console.WriteLine(i);
        int? i2 = 22;
        i2 = i ?? 0;
        // Console.WriteLine(i2);

        string s = null;
        string s2;
        s2 = s ?? string.Empty;
    }
    #region 이넘
    public enum Category
    {
        Cake = 100,
        IceCream = 13,
        Bread
    }

    enum City
    {
        Seoul,
        Deajun,
        Busan = 5,
        Jeju = 10
    }
    enum EnglishDay
    {
        Sunday, Monday, Tuesday, Wednesay, Thusday, Friday, Saturday
    }
    [Flags]
    enum Border
    {
        None = 0,
        Top = 1,
        Right = 2,
        Bottom = 4,
        Left = 8
    }
    static void EnumSample()
    {
        City myCity = City.Jeju;
        myCity = City.Seoul;
        int cityValue = (int)myCity;

        if (myCity == City.Seoul)
        {
            Console.WriteLine("조선의 궁궐에 당도한것을 환영하오 낯선이여. 난 이나라를 굽어살피는 깨우친 임금 세종이오.");
        }
        if (cityValue == 10)
        {
            Console.WriteLine("제주도");
        }
        EnglishDay englishDay = EnglishDay.Thusday;
        if (englishDay == EnglishDay.Saturday || englishDay == EnglishDay.Sunday)
        {
            Console.WriteLine("하루죙일 놀아라");
        }

        Border b = Border.Top | Border.Bottom;
        if ((b & Border.Top) != 0)
        {
            if (b.HasFlag(Border.Bottom))
            {
                Console.WriteLine(b.ToString());
            }
        }
        b = Border.Top | Border.Left | Border.Bottom | Border.Right;
    }
    #endregion 이넘
    static async Task StringSample()
    {
        string s1 = "C#";
        string s2 = "Programing";

        string s3 = s1 + " " + s2;
        // Console.WriteLine("String : {0} {1}", s1, s2);
        // Console.WriteLine($"String : {s1} {s2}");

        string s3sub = s3.Substring(1, 5);
        // Console.WriteLine("Sub : {0}", s3sub);

        string s = "C# Studies";
        // for (int i = 0; i < s.Length; i++)
        // {
        //     Console.WriteLine("{0} : {1}", 1, s[i]);
        // }

        string str = "Hello";
        char[] charArray = str.ToCharArray();
        for (int i = 0; i < charArray.Length; i++)
        {
            // Console.WriteLine(charArray[i]);
        }

        char[] charArr2 = ['A', 'B', 'C', 'D'];
        s = new string(charArr2);
        // Console.WriteLine(s);

        char c1 = 'A';
        char c2 = (char)(c1 + 3);
        // Console.WriteLine(c2);

        StringBuilder sb = new StringBuilder();
        string s6 = "";
        for (int i = 1; i <= 26; i++)
        {
            // sb.Append(i.ToString());
            // sb.Append(System.Environment.NewLine);
            s6 += i.ToString();
            s6 += System.Environment.NewLine;
        }
        // string s5 = sb.ToString();

        Console.WriteLine(s6);
    }
    static void CodingGuide()
    {
        /*
        int sum = 0;
        bool condition = false;
        if (condition)
        {
            sum++;
        } 
        else
        {
            sum--; 
        }
        for (int i = 0; i < 100; i++)
        {
            ArraySample2();
            ArraySample();
        }

        int category = 1;

        switch (category)
        {
            case 0: 
                ArraySample();
                break;
            case 1:
                {
                    int n = 1;
                    ArraySample2();
                }
                break;
        }
        */

        bool isValid = false;
        int a = 0, b = 0;
        // if (isValid == true) a = 2;
        if (isValid) a = 2;

        // if (isValid == false) b = 2;
        if (!isValid) b = 2;

        Console.WriteLine("a : {0}, b : {1}", a, b);

    }
    static void ArraySample2()
    {
        string[] players = new string[10];
        // string[] Regions = new string[3]{"서울", "경기", "부산"};
        string[] Regions = { "서울", "경기", "부산" };

        Console.WriteLine("{0}, {1}", players.Length, Regions.Length);

        string[,] Depts = { { "김", "경리" }, { "이", "총무" } };
        int[,] dsum = new int[3, 2];
        // dsum[0, 0] = 0;
        // dsum[0, 1] = 1;
        // dsum[0, 2] = 2;


        // int[,] dsum2 = new int[3, 2]{{0, 1}, {2, 3}, {4, 5}};
        int[,] dsum2 = { { 0, 1 }, { 2, 3 }, { 4, 5 } };
        string[,,] Cubes;

        int[][] A = new int[3][];
        A[0] = new int[2];
        A[1] = new int[3] { 1, 2, 3 };
        A[2] = new int[4] { 1, 2, 3, 4 };

        A[0][0] = 1;
        A[0][1] = 2;

        int total = 0;
        int[] scores = { 80, 78, 60, 90, 100 };
        total = CalculateSum(scores);
        // for (int i = 0; i < scores.Length; i++)
        // {    
        //     total += scores[i];
        // }

        Console.WriteLine("{0}", total);

    }

    static int CalculateSum(int[] scoresArray)
    {
        int sum = 0;
        for (int i = 0; i < scoresArray.Length; i++)
        {
            sum += scoresArray[i];
        }
        return sum;
    }
    static void DicSample()
    {
        Dictionary<int, string> emp = new Dictionary<int, string>();
        emp.Add(1001, "Jane");
        emp.Add(1002, "Tom");
        emp.Add(1003, "Cindy");
        string name = emp[1002];
        // Console.WriteLine(name);

        Dictionary<string, int> scores = new Dictionary<string, int>();
        scores.Add("철수", 98);
        scores.Add("영희", 95);
        // scores.Add("철수", 60);
        int score = scores["철수"];
        foreach (KeyValuePair<string, int> kv in scores)
        {
            Console.WriteLine("{0} : {1}", kv.Key, kv.Value);
        }
        if (scores.ContainsKey("철수"))
            Console.WriteLine(score);

        // sorted dictionary
        SortedDictionary<int, string> tmap = new SortedDictionary<int, string>();
        tmap.Add(1001, "Tom");
        tmap.Add(1003, "John");
        tmap.Add(1010, "Irina");

        string name1010 = tmap[1010];

        foreach (KeyValuePair<int, string> kv in tmap)
        {
            Console.WriteLine("{0}:{1}", kv.Key, kv.Value);
        }
    }
    static void HashTableSample()
    {
        Hashtable ht = new Hashtable();
        ht.Add("irina", "Irina SP");
        ht.Add("tom", "Tom Cr");

        // if(ht.Contains("tom"))
        // {
        //     Console.WriteLine(ht["tom"]);
        // }

        Hashtable scores = new Hashtable();
        scores.Add("철수", 98);
        scores.Add("영희", "95");
        int score = (int)scores["철수"];
        Console.WriteLine(score);
    }

    static void StackSample()
    {
        Stack<int> s = new Stack<int>();
        s.Push(10);
        s.Push(8);
        s.Push(16);
        Console.WriteLine("Peek : " + s.Peek());
        Console.WriteLine(s.Pop());
        Console.WriteLine(s.Pop());


    }
    static void QueueSample()
    {
        Queue<int> q = new Queue<int>();
        q.Enqueue(120);
        q.Enqueue(130);
        q.Enqueue(150);
        Console.WriteLine("Peek : " + q.Peek()); // 간보기
        Console.WriteLine(q.Dequeue());
        Console.WriteLine(q.Dequeue());
        Console.WriteLine(q.Dequeue());
        // int next = q.Dequeue();

    }
    static void ListSample()
    {
        List<int> myList = new List<int>();
        myList.Add(88);
        myList.Add(90);
        myList.Add(75);
        myList.Sort();
        // Console.WriteLine(myList[0]);       
        // Console.WriteLine(myList[1]);    
        // Console.WriteLine(myList[2]);    
        for (int i = 0; i < myList.Count; i++)
        {
            Console.WriteLine(myList[i]);
        }
    }
    static void ArraySample()
    {
        int[] scores = new int[100];
        scores[0] = 90;
        int val = scores[0];
        float[] fs = new float[10];
        fs[0] = 12.3f;
        Console.WriteLine(fs[2]);

        int sum = 0;
        int[] nums = new int[10];

        Random rand = new Random();

        for (int i = 0; i < nums.Length; i++)
        {
            nums[i] = rand.Next() % 100;
        }
        for (int i = 0; i < nums.Length; i++)
        {
            sum += nums[i];
        }
        Console.WriteLine(sum);
    }
    static void HelloWorld()
    {
        // writeline은 내용을 콘솔에 표시하고 다음줄로 간다.

        /* //여러줄 주석을 한번에 묶는 법
        Console.WriteLine("Hello, World!");
        Console.WriteLine("Hello, World!");
        Console.WriteLine("Hello, World!");
        */

        int a = 0; // a에 0을 할당한다.
        Console.WriteLine("Hello, World!");
    }
    static int globalVar = 7;
    static void Varialbe()
    {
        int localVar = 5;
        const int MAX_VAL = 100;
        Console.WriteLine(localVar);
        Console.WriteLine(globalVar);
        Console.WriteLine(MAX_VAL);
    }
    static void DataType()
    {
        bool isRight = true;
        Console.WriteLine(isRight);

        int age = 30;
        Console.WriteLine("age : " + age);
        Console.WriteLine(sizeof(int));

        float size = 10.5f;
        Console.WriteLine(sizeof(float));

        // byte abc = 0;
        // sbyte sabc = 0;
        // Console.WriteLine("Byte : " + sizeof(byte) + "byte");

        char chr = 'A';
        Console.WriteLine(sizeof(char));

        string str = "aaa";
        Console.WriteLine(str.Length);

        DateTime dt = new DateTime(2026, 10, 02, 11, 44, 00);
        Console.WriteLine(dt);

        // max/min value
        Console.WriteLine(int.MaxValue);
        Console.WriteLine(decimal.MaxValue);

        // Nullable
        int? i = null;
        bool? bi = null;
        // if (bi == true) i = 1;
        if (bi == true)
        {
            i = 1;
        }
        else if (bi == false)
        {
            i = 0;
        }
        else
        {
            i = -1;
        }

        Console.WriteLine(i);
    }
}
