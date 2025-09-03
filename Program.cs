using System;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Xml.Schema;

namespace ConsoleApp1
{
    class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            // 1
            // Задание а
            /*
            bool Variable_bool = true;
            byte Variable_byte = 4;
            sbyte Variable_sbyte = 12;
            short Variable_short = 1123;
            ushort Variable_ushort = 50000;
            int Variable_int = 17;
            uint Variable_uint = 1000000;
            long Variable_long = -17324;
            ulong Variable_ulong = 111111;
            char Variable_char = '\0';
            double Variable_double = 12.3d;
            float Variable_float = 223.3f;
            Console.WriteLine("Введите значение для bool");
            Variable_bool = Convert.ToBoolean(Console.ReadLine());
            Console.WriteLine(Variable_bool);
            Console.WriteLine("Введите значение для byte");
            Variable_byte = Convert.ToByte(Console.ReadLine());
            Console.WriteLine(Variable_byte);
            Console.WriteLine("Введите значение для sbyte");
            Variable_sbyte = Convert.ToSByte(Console.ReadLine());
            Console.WriteLine(Variable_sbyte);
            Console.WriteLine("Введите значение для short");
            Variable_short = Convert.ToInt16(Console.ReadLine());
            Console.WriteLine(Variable_short);
            Console.WriteLine("Введите значение для ushort");
            Variable_ushort = Convert.ToUInt16(Console.ReadLine());
            Console.WriteLine(Variable_ushort);
            Console.WriteLine("Введите значение для int");
            Variable_int = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(Variable_int);
            Console.WriteLine("Введите значение для uint");
            Variable_uint = Convert.ToUInt32(Console.ReadLine());
            Console.WriteLine(Variable_uint);
            Console.WriteLine("Введите значение для long");
            Variable_long = Convert.ToInt64(Console.ReadLine());
            Console.WriteLine(Variable_long);
            Console.WriteLine("Введите значение для ulong");
            Variable_ulong = Convert.ToUInt64(Console.ReadLine());
            Console.WriteLine(Variable_ulong);
            Console.WriteLine("Введите значение для char");
            Variable_char = Convert.ToChar(Console.ReadLine());
            Console.WriteLine(Variable_char);
            Console.WriteLine("Введите значение для double");
            Variable_double = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine(Variable_double);
            Console.WriteLine("Введите значение для float");
            Variable_float = float.Parse(Console.ReadLine()); //Variable_float = Convert.ToSingle(Console.ReadLine());
            Console.WriteLine(Variable_float);

            //Задание b

            byte x = 123; int X = x;
            short y = 100; long Y = y;
            int z = 322; long Z = z;
            uint r = 90; ulong R = r;
            ushort e = 100; uint E = e;

            short xx = 15; ulong XX; XX = (ulong)xx;
            double yy = 15.4; int YY; YY = (int)yy;
            long zz = 154; byte ZZ; ZZ = (byte)zz;
            float rr = 154; long RR; RR = (long)rr;
            ushort ee = 154; byte EE; EE = (byte)ee;

            //Задание c

            float i = 202.5f;
            object O = i;
            int j = (int)O;
            int k = (short)O;
            object J = k;
            float l = (float)J;

            //Задание d

            var Dec_1 = "sss";
            var Dec_2 = 5;
            var Dec_3 = 6;
            Console.WriteLine(Dec_1 + Dec_2);
            Console.WriteLine(Dec_3 + Dec_2);

            //Задание e

            int? num_1 = null;
            Nullable<int> num_2 = 5;
            Console.WriteLine(num_1.GetValueOrDefault(10));
            Console.WriteLine(num_2.GetValueOrDefault(10));
            int? num_3 = num_1 + 7;
            Console.WriteLine(num_3);
            num_3 = num_2 + 7;
            Console.WriteLine(num_3);

            //Задание f

            var LLL = 25;
            //LLL = "asd";
            
            // 2

            // Задание a

            string phrase = "dddeee";
            string uio = "dddeef";
            Console.WriteLine(String.Compare(uio, phrase));

             // b

            string stroke_1 = "hello ";
            string stroke_2 = "world";
            string stroke_3 = stroke_1 + stroke_2;
            Console.WriteLine(stroke_3);
            stroke_3 = stroke_2;
            stroke_3 = String.Copy(stroke_1);
            Console.WriteLine(stroke_3.Substring(3));
            stroke_3 = stroke_1 + stroke_2;
            string[] stroke_4 = stroke_3.Split(' ');
            string stroke_5 = stroke_3.Insert(3, stroke_1);
            stroke_5 = stroke_5.Remove(6);
            stroke_5 = stroke_5.Replace("h", "o");
            string name = "Ivan";
            Console.WriteLine($"Hello, {name}!");

            // c

            string emp_1 = String.Empty;
            string emp_2 = null;
            if (String.IsNullOrEmpty(emp_1))
                Console.WriteLine("very good");
            else
                Console.WriteLine("not good");
            Console.WriteLine("Enter your name: ");
            string text = Console.ReadLine();
            if (String.IsNullOrEmpty(text))
                Console.WriteLine("Enter your name!");
            else
                Console.WriteLine($"Hello, {text}!");

             // d

            StringBuilder stringBuilder = new StringBuilder("halo");
            stringBuilder.Insert(0, "sss");
            stringBuilder.Remove(0, 2);
            stringBuilder.AppendFormat("dd");
            Console.WriteLine(stringBuilder.ToString());
            
            // Задание 3

            // a

            int[,] array = { { 1, 2, 3 },{ 4, 5, 6 } };
            Console.WriteLine(array);
            int rows = array.GetUpperBound(0) + 1;
            int columns = array.GetUpperBound(1) + 1;
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    Console.Write($"{array[i, j]}");
                }
                Console.WriteLine();
            }
            
            // b

            string[] arr = new string[] {"hello", "world"};
            var str = string.Join(" ", arr); 
            Console.WriteLine(str);
            Console.WriteLine(arr.Length);
            Console.WriteLine("Введите номер позиции, которую хотите заменить: ");
            int chose = Convert.ToInt32(Console.ReadLine());
            
            while(chose < 1 ||  chose > arr.Length) 
            {
                Console.WriteLine("Введите номер позиции, которую хотите заменить: ");
                chose = Console.Read();
            }
            for (int i = 0; i < arr.Length; i++)
            {
                if ((i + 1) == chose)
                {
                    Console.WriteLine("Введите замену: ");
                    arr[i] = arr[i].Replace(arr[i], Console.ReadLine());
                }
            }
            var str_1 = string.Join(" ", arr);
            Console.WriteLine(str_1);
            
            // c

            int[][] numbers = { new int[2], new int[3], new int[4] };
            for (int i = 0; i < numbers.Length; i++)
            {
                for (int j = 0; j < numbers[i].Length; j++)
                {
                    numbers[i][j] = Convert.ToInt32(Console.ReadLine());
                }
            }
            for (int i = 0; i < numbers.Length; i++)
            {
                for (int j = 0; j < numbers[i].Length; j++)
                {
                    Console.Write($"{numbers[i][j]} \t");
                }
                Console.WriteLine();
            }

            // d

            var a = new int[] { 1, 2, 3, 4, 5};
            string stroke = "sdffdsf we fwe ewf";
            var b = stroke;
            
            // Задание 4

            // a 

            (int ccc, string, char, string, ulong) tt = (45, "aaa", 'd', "qwerty", 2000);
            Console.WriteLine(tt);
            Console.WriteLine(tt.ccc + " " + tt.Item2);
            var (age, sex)  = (45, "man");
            Console.WriteLine(sex);
            var ttt = ("office", 77);
            var rrr = ("office", 747);
            var (dest, distance) = ttt;
            Console.WriteLine(dest + distance);
            var person = ("Иван", "Иванов", 25);
            var (firstName, _, Age) = person;
            Console.WriteLine($"Имя: {firstName}, Возраст: {Age}");
            Console.WriteLine(rrr == ttt);
            

            // Задание 5
            void Func(int[] numbers, string stroka)
            {
                Random random = new Random();
                for (int i = 0; i < 4; i++)
                {
                    numbers[i] = random.Next(1, 100);
                    Console.Write($"{numbers[i]} \t");
                }
                stroka = Console.ReadLine();
                (int max, int min, int sum, string letter) result = (0, 100, 0, "");
                for (int i = 0; i < 4; i++)
                {
                    if(result.max < numbers[i])
                    {
                        result.max = numbers[i];
                    }
                    if(result.min > numbers[i])
                    {
                        result.min = numbers[i];
                    }
                    result.sum = result.sum + numbers[i];
                }
                result.letter = stroka.Substring(0, 1);
                Console.WriteLine(result);
            }
            int[] g = new int[4];
            Func(g, "");
            */

            // Задание 6

            void Ch()
            {
                unchecked
                {
                    int jok_1 = 2147483647;
                    Console.WriteLine(jok_1 + 1);
                }
            }
            void CHh()
            {
                checked
                {
                    int jok_2 = 2147483647;
                    Console.WriteLine(jok_2 + 1);
                }
            }
            Ch();
            CHh();
        }
    }
}
