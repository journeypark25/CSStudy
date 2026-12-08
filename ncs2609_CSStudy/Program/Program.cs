using System.ComponentModel;
using System.Collections;
using System.Text;
namespace CSStudy;

using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Net;
using System.Security.Cryptography;




class Program
{   delegate bool Check(int n);
//         static bool IsEven(int n){return n%2 ==0;}
    static void  Main(string[] args)
    {

        string filename = "C:\\Temp\\1.txt";
        string filename2 = @"C:\Temp\1.txt";
        string multiline = @"쓰다보니 길어져서
        다음줄로 하고 싶다
        다음줄
        되네";
        string code = @"
        public string ReadFile(string filename){
        }
        ";

    }
    static void TupleSample()
    {
            var list = new List<int>{1,2,3,4,5};
        var r = Calculate(list);
        Console.WriteLine($"{r.count}개, 총합: {r.sum}");
    }
    void Cal1(List<int> list, out int cnt, out int sum, out double avg)
    {
        
    }
    static void temp_a()
    {
            //     GetXY(out var a, out var b);
    //     int d= 5;
    //     AddTen(ref d);
    //     Console.WriteLine(d); //d+=5;
    //     MakeTen(out int e); // 초기화 없이, 선언도 같이
    //     Console.WriteLine(e);

    //     GetXY(out var f, out var g);
    //     GetXY(out var h, out _);
    //     Console.WriteLine(h);

    // // int number;
    // // bool success = int.TryParse("a123", out number);
    // bool success = int.TryParse("a123", out int number);
    // string input = "123";
    // if(int.TryParse(input, out var result))
    //     {
    //         Console.WriteLine(result);
    //     }

    //   if(!int.TryParse(input,_))
    //     {
    //         Console.WriteLine("숫자만 입력하세요");
    //     }
    }
    static(int count, int sum, double average) Calculate (List<int> list)
    {
        int cnt =0, sum=0;
        double avg = 0;
        cnt = list.Count;
        sum = list.Sum();
        avg = sum / cnt;
        return (cnt, sum, avg);
    }
    static void Divide(int a, int b, out int q, out int r)
    {
        q = a/b;
        r= a%b;
        //몫만 필요할때
        Divide(17,5,out var qq, out_);

        //나머지만 필요할때
    }
    static void test_()
    {
        
        // // int? cnt;
        // // if(rows == null)
        // // {
        // //     cnt = null;
        // // }
        // // else
        // // {
        // //     cnt = rows.Count;
        // // }
        // int? cnt = rows?.Count;
        // int cnt2 = rows?.Count; //int 는 null을 받을 수 없는 타입/
        // int cnt2 = rows?.Count ?? 0;  //null이면 0을 넘김
        // List<int> list;
        // if(list == null)
        // {
            
        // }
        // list.Add(a ??= 1);
        // list.Add(b ??= 2);
      

        //     return list;
        // int? a = null;
        // int b = a ?? 1;
        // // b=1, a=null
        // a ??= 100; //a=100;

        // // Console.WriteLine("계산 시작");
        // // // 오래걸리는 계산을 다른 스레드에 맡김(맡기고 다음 줄로 넘어감)
        // // Task<int> task1 = Task.Run(()=> Longcalc(5));
        // // Console.WriteLine("계산은 맡겨두고, 다른일 하는 중...");
        // // //결과가 필요하니 기다림
        // // int sum = await task1;
        // // Console.WriteLine($"Sum = {sum}");
    }
    static void MakeTen(out int n)
    {
        n= 10;

    }
    static void AddTen(ref int n)
    {
        n = n+10;
    }
    static void GetXY(out int x, out int y)
    {
    x=10; y=20;
    }
static int Longcalc(int times)
    {
        int result =0;
        for(int i=0; i<times; i++)
        {
            result+=i;
            Thread.Sleep(1000);//오래 걸리는 작업 흉내
            Console.WriteLine($"{i}번쨰 계산 완료");
        }
        return result;
    }
void dynamicExample()
    {
          // List<string> list = new List<string>{"Apple", "Grape", "Banana"};
        // IEnumerable<string> q = list.
        //         Where(p=>p.StartsWith("A"));
        // var nums = new Sere(p=>p%3==0);
        // List<int. arr = v.ToList();
        // Array.ForEach(nameof=>Console.WriteLine(n));

        // var t = new{ Name = "Kim", Age = 20};

    // Action a = () =>Console.WriteLine("Hi!");
    // Action<string> p =s=> Console.Write(a);
    // p("abc");
    
    }
void RunTest()
    {
        var v = new[]
        {
            new {},
            new {},
            new {},
        };
        var list = v.Where(p=> p.Age >=30)
        .Select(p=> new {p.Name, p.Age});
    }
   static void LambdaSampl3()
    {
        
          Check c1 = IsEven;
        Check c3 = n=> n%2==0;
        Check c2 = delegate(int n){return n%2==0;};
        Console.WriteLine(c1(4));
        Console.WriteLine(c2(5));
        // 1. 익명 메서드
        Calc cmin = delegate (int i1, int i2) { return i1 - i2; };
        Calc cmul = delegate (int i1, int i2) { return i1 * i2; };

        // 2. 델리게이트 호출 후 결과 합산
        int ia = cmin(10, 3) + cmul(10, 3);
        Console.WriteLine(ia); // 37

        // 3. 람다 식
        Calc cmin2 = (int i1, int i2) => { return i1 - i2; };
        Calc cmul2 = (i, j) => i * j;

        Console.WriteLine(cmin2(10, 3)); // 7
        Console.WriteLine(cmul2(10, 3)); // 3
   
        
    }
static void Area_Click(object sender)
    {
        area.Text = "MyArea 클릭!";
    }
void RunSort()
    {
        int[] a = [5,53,3,7,1];
        //올림차순으로 정렬
        Util.CompareDelegate compA = AscendingCompare;
        Util.Sort(a, compA);

        //내림차순으로 정렬
        // Util.CompareDelegate comp = DescendingCompare;
    }
    //CompareDelegate와 동일한 prototype
    int AscendingCompare(int i1, int i2)
    {
        if(i1 == i2) return 0;
        return (i2-i1) >0? 1: -1;

    }
    int DescendingCompare(int i1, int i2)
    {
        if(i1 == i2) return 0;
        return (i1-i2) >0? 1: -1;
        
    }
    static void btn_click(object sender, EventArgs e)
    {
        Console.WriteLine("버튼 클릭");
    }
    static int Calc(int a, int b , string calcType)
    {
        switch (calcType)
        {
            case "+": return a+b;
            case "-": return a-b;
            case "*": return a*b;
            case "/": return a/b;
           default: return 0;
        }
    }
    static void Method1(string name,int age, int score )
    {
        Console.WriteLine("이름: {0}({1}), {2}", name, age,score);
        Console.WriteLine($"이름: {name}({age}), {score}");
    }
   static void SwapSample()
    {
        int a = 10;
        int b =5;
       // MyUtil.Swap(10,5);
    }
    static bool GetData(int a, int b , out int c, out int d)
    {
        c = a+b;
        d= a-b;
        return true;
    }
    static double GetData(ref int a, ref double b)
    {
        return ++a*++b;
    }
    private void Calculate(int a)
    {
        Console.WriteLine("a={0}",a);
        a*=2;
        Console.WriteLine("a={0}",a);
    }
// static void TryCatchSample()
//     {
//         try{//ExceptionSample(0);
//       //  ExceptionSample(5);}
//         catch(Exception e){Console.WriteLine("예외발생: {0}",e);}
//       //  catch(IndexOutOfRangeException e)
//        // {
//        //     Console.WriteLine("예외발생: 배열 범위 벗어남");
//        //     throw e;
//         }
//       //  catch(Exception e)
//       //  {
//       //      Console.WriteLine("예외발생: {0}",e.Message);
//      //   }
//         // finally
//         // {
//         //     Console.WriteLine("무조건 실행");
//         // }
//    // }

    static void ClassStudy()
    {
        Class2 cs2 = new Class2();
        cs2.RunClass2();
        Class2 cs22 = new(0);
        cs22.RunClass2();
        Class1 cs11 = new();
        cs11.Calculate(1,2);
        List<int> list1 = new List<int>();
        List<int> list2 = new();

        var cs12 = new Class1();
    }
    static void ArrayLength()
    {
        // int[] arr = new int [10]{0,1,2,3,4,5,6,7,8,9};
        // int[] arr = new int []{0,1,2,3,4,5,6,7,8,9};
        // int[] arr = new int{0,1,2,3,4,5,6,7,8,9};
         int[] arr = [0,1,2,3,4,5,6,7,8,9];
         int[] arr2 = arr[..^1];

         Util.PrintArray(arr2);

         string str = "Hello World";
         string s1 = str[..5];
         Console.WriteLine(s1);
         var arr3 = Array.Empty<int>();
       
    }
static void ExceptionSample(int val)
    {
        Console.WriteLine("start Sample...");
        int[] arr = new int[3] {0,1,2};
        arr[val] = 0;
        int sum = 100/val;
        Console.WriteLine("end Sample...");
    }
static void ConstSample()
    {
        const int CSI = 1;
        const float PI = 3.1415f;
        
        Console.WriteLine(CSI);
    }
static void repeatSample()
    {
        for(int i=0; i < 100; i++)
        {
            if(i%2==0) continue;
            //Console.WriteLine(i);
        string[] array = ["AB","CD","EF"];// new string[]{"AB",'CD","EF"};
        foreach(string s in array)
            {
                Console.WriteLine("string: {0}",s);
                foreach(char c in s)
                {
                    Console.WriteLine("char: {0}", c);                      
                    
                }

               } 
               //foreach(var item in)
               var dic = new Dictionary<int, char>();
               dic.Add(3,'a'); dic.Add(5,'z');
               foreach(var item in dic)
            {
                Console.WriteLine("{0} : {1}", item.Key, item.Value);
            }

            string[,,] arr= new string[,,]
            {
                {{"1","2"},{"11","22"},
                {"3,","4"},{"33","44"}}};

            
// for(int i1=0; i1 < arr.GetLength(0); i1++)
//             {
//                 for(int j=0; j < arr.GetLength(1); j++)
//                 {
//                     for(int k=0; k<arr.GetLength(2); k++)
//                     {
//                         Console.WriteLine(arr[i1,j,k]);
//                     }
//                 }
//             }
            

            foreach(var item in arr) Console.WriteLine(item);
            int i2=1;
            while (i2 <= 10)
            {
                i2++;
                if(i2<4) continue;
                Console.WriteLine(i2);
                if(i2==7) break;
            }
            i2=10;
            while (i2 < 10)
            {
                Console.WriteLine(i2); i2++;
            }

            do
            {
                if (i2 > 10)
                {
                    Console.WriteLine("맞는 값이 없음");
                }
                else
                {
                    Console.WriteLine(i2);
                }
                i2++;
            } while (i2 <= 10);
            var KeyList = new List<char>();
            ConsoleKeyInfo key;
            do
            {
                key = Console.ReadKey();
                KeyList.Add(key.KeyChar);
            }while(key.Key != ConsoleKey.Q);
            Console.WriteLine();
            foreach(var item in KeyList)
            {
                Console.Write(item);
            }
            
    }
    
    
    
    }
    static void OperatorSample()
    {
        int a= (1+2-3)*(4/5)%6;
        a+=3;
        int b =0;
        


    }
    enum City
    {
        Seoul,
        Daejeon,
        Busan = 5,
        Jeju = 10
    }
    public enum Category{
        Cake,
        IceCream,
        Bread
    }
    enum EnglishDay
    {
        Sunday, Monday, Tuesday, wednesday, Thursday, Friday, Saturday
    }

    [Flags]
    enum Border
    {
        None = 0, Top =1, Right = 2, Bottom = 4, Left = 8
    }
    static void EnumSample()
    {
        City myCity; myCity = City.Seoul; 
        int cityValue = (int)myCity;
        Console.WriteLine(cityValue);
        if(myCity == City.Seoul) Console.WriteLine("Welcome To Seoul");

        EnglishDay englishDay = EnglishDay.Thursday;
        if(englishDay == EnglishDay.Saturday || englishDay == EnglishDay.Sunday)
        {
            Console.WriteLine("Play all day..");
        }
        Border b = Border.Top | Border.Bottom;

        if ((b & Border.Top) != 0)
        {
            if (b.HasFlag(Border.Bottom))
            {
                Console.WriteLine(b.ToString());
            }
        } 
    }
    static void StringSample()
    {
        string s1 = "C#";
        string s2 = "Programming";

        String s3 = s1 + " " + s2;
        //    Console.WriteLine("String: {0} {1}",s1,s2);

        Console.WriteLine($"String:{s1}{s2}");
        string s3sub = s3.Substring(1, 5);
        Console.WriteLine("Sub: {0}", s3sub);

        string s = "C# studies";
        for (int i = 0; i < s.Length; i++)
        {
            Console.WriteLine("{0} {1}", i, s[i]);
        }
        char[] charArr2 = ['A', 'B', 'C', 'D'];
        string s34 = new string(charArr2);
        Console.WriteLine(s34);

        Char c1 = 'A';
        Char c2 = (char)(c1 + 3);
        Console.WriteLine(c2);

        StringBuilder sb = new StringBuilder();
        for (int i = 1; i <= 26; i++)
        {
            sb.Append(i.ToString());
            sb.Append(System.Environment.NewLine);
        }
        String s20 = sb.ToString();
        Console.WriteLine(s20);
        bool isValid = false;
        int a = 0, b = 1;
        if (isValid) a = 2;
        if (!isValid) b = 2;
        Console.WriteLine("a: {0}, b: {1}",a,b);

    }
    // public string Name
    // {
    //     get { return this.name; }
    //     set { this.Name = value; }
    // }
    static void CodingGuide()
    {
        bool condition = false;
        if (condition)
        {
            ArraySample2();
        }
        else ArraySample2();

        //나쁜 표현
        if (condition)
        {

            ArraySample2();
        }
        else
        {
            // 자바식 표현
        }

        for (int i = 0; i < 100; i++)
            ArraySample2();


        //예외처리
        int category = 0;
        switch (category)
        {
            case 0:
                // ArraySample();
                break;

            case 1:
                {
                    ArraySample2();
                }
                break;
        }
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
    static void ArraySample2()
    {
        string[] players = new string[10];
        // string[] Regions = {"서울","경기","부산"};
        string[] Regions = new string[3] { "서울", "경기", "부산" };
        // Console.WriteLine(players.Length+","+Regions.Length);
        Console.WriteLine("{0},{1}", players.Length, Regions.Length);

        // string[,] Dept = new string[,]{};
        string[,] dept = { { "김", "경리" }, { "이", "총무" } };
        // int[,] dsum = new int[,];
        int[,] dsum = new int[3, 2];
        dsum[0, 0] = 0; dsum[0, 1] = 1; dsum[1, 0] = 2; dsum[1, 1] = 3; dsum[2, 0] = 4; dsum[2, 1] = 5;
        // dsum[0,2] =2; 배열 크키 초과
        // int[,] dsum2 = new int[3,2]{{0,1},{2,3},{3,4}};
        int[,] dsum2 = { { 0, 1 }, { 2, 3 }, { 3, 4 } };

        // string[,,] cubes; //3차원 배열 선언
        //가변배열
        // int[][] a= new int[3][];
        int[][] a = new int[3][];
        a[0] = new int[2]; a[0][0] = 1; a[0][1] = 2;
        a[1] = new int[3] { 1, 2, 3 };
        a[2] = new int[] { 1, 2, 3, 4 };

        int total = 0;
        int[] scores = { 80, 78, 60, 90, 100 };
        total = CalculateSum(scores);
        // for(int i=0; i<scores.length; i++)
        // {
        //     total += scores[i];
        // }
        // Console.WriteLine("합계: "+ total);
        // foreach(int item in scores)
        // {
        //     total+=item;
        // }

        Console.WriteLine("합계: {0}", total);


    }
    static void DicSample()
    {
        Dictionary<int, string> emp = new Dictionary<int, string>();
        emp.Add(1001, "Jane");
        emp.Add(1002, "Tom");
        emp.Add(1003, "Cindy");
        string name = emp[1002]; Console.WriteLine(name);
        Dictionary<string, int> scores = new Dictionary<string, int>();
        scores.Add("철수", 98);
        scores.Add("영희", 95);
        int score = scores["철수"];

        Hashtable scores_ = new Hashtable();
        scores_.Add("철수", 90); scores_.Add("영희", "95");
        Console.WriteLine(scores_["철수"]);
        // int score = (int)scores["철수"];

        string keystring = "영희";
        if (scores.ContainsKey(keystring)) Console.WriteLine(scores[keystring]);

        if (scores.ContainsKey("철수")) Console.WriteLine(score);
        SortedDictionary<int, string> tmap = new SortedDictionary<int, string>();
        tmap.Add(1001, "Tom");
        tmap.Add(1013, "John");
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
        ht.Add("som", "pje");
        ht.Add("irina", "Irina SP");
        ht.Add("Tom", "Tom Cr");
        if (ht.Contains("som")) Console.WriteLine(ht["som"]);
        else Console.WriteLine("No SOM Data");
    }
    static void StackSample()
    {
        Stack<int> s = new Stack<int>();
        s.Push(10); s.Push(8); s.Push(16);
        Console.WriteLine("Peek:" + s.Peek());
        Console.WriteLine(s.Pop()); Console.WriteLine(s.Pop());


    }
    static void QueueSample()
    {
        Queue<int> q = new Queue<int>();
        q.Enqueue(120); q.Enqueue(130); q.Enqueue(150);
        Console.Write("Queue Peek: ");
        Console.WriteLine(q.Peek());
        Console.WriteLine(q.Dequeue());
        Console.WriteLine(q.Dequeue());

    }
    static void ListSample()
    {
        List<int> myList = new List<int>();
        myList.Add(88); myList.Add(90);
        myList.Add(75); myList.Sort();
        // Console.WriteLine(myList[0]); Console.WriteLine(myList[1]); Console.WriteLine(myList[2]);

        for (int i = 0; i < myList.Count(); i++)
        {
            Console.WriteLine(myList[i]);
        }
        Console.WriteLine("Hello, World!");
    }
      // int ret = Calc(10,2,"+");
// Method1("홍길동",18,95);
// Method1(name="홍길순",age:19, score:80);
// Method1(score:30, age:30, name="아무개");
        // int a= 10;
        // int b=5;
        // Swap(ref a,ref b);
        // Console.WriteLine($"a={a}, b={b}");
        // //ref 초기화 필요
        // int x = 1;
        // double y = 1.0;
        // double ret = GetData(ref x, ref y);

        // //out 초기화 불필요
        // int c,d;
        // bool bret = GetData(10,20,out c, out d);
            // Program p = new Program();
            // Program P = new();
            // int val = 100;
            // P.Calculate(val);
            // Console.WriteLine($"val = {val}");

        //배열로 생성
        // MyCustomer[] mcArr = new MyCustomer[3];
        // for(int i=0; i<mcArr.Length; i++)
        // {
        //     mcArr[i] = new();
        // }
        // mcArr[0] = new();
        // mcArr[0].Name = "아무개";
        // mcArr[0].Age = 25; mcArr[0].isMen = false;
        // mcArr[1] = new MyCustomer("홍길동",20, true);
        //  mcArr[2] = new MyCustomer("홍길동",20, true);

        // ArrayLength();


        /*
        MyCustomer mc = new MyCustomer();
        mc.Name = "박주언";
        mc.Age = 5;
        mc.isMen = false;
        string str = mc.GetCustomerData();
        Console.WriteLine(str);

        MyCustomer mc2 = new MyCustomer("홍길동",20, true);
        Console.WriteLine(mc2.GetCustomerData());

        MyCustomer mc3 = new MyCustomer("홍길순",18,false);
        Console.WriteLine(mc3.GetCustomerData());
*/
            // TryCatchSample();
        // ConstSample();
            // repeatSample();
            // EnumSample();
       // StringSample();
        // CodingGuide();v
        // ListSample();
        // QueueSample();
        // HashTableSample();
        // DicSample();
        // ArraySample2();
        // int[] add = [1,2,3];
// string str = MyUtility.Convert(123);
// int i = MyUtility.ConverBack(str);
// WebUtility.PrintAray(arr);

    //     Scores s = new Scores();
    //     s.Data[0] = 10;
    //     s[0] = 100;
    //     Console.WriteLine(s.Data[0]);
    //     Console.WriteLine(s[0]);
    //     // MyButton btn = new();
    //     // btn.click += new EventHandler(btn_click);
    //     // btn.Text = "Run";
    // Phonebook book = new();
    // book["철수"] = "010-1234-5678";
    // Console.WriteLine(book["철수"]);
}
