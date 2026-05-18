using System;
using System.Text;
namespace Практична_робота_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Console.OutputEncoding = Encoding.UTF8;
            int choice;
            do
            {
                Console.WriteLine("\n=============МЕНЮ-ВАРІАНТ-1=============");
                Console.WriteLine("1. Блок 1");
                Console.WriteLine("2. Блок 2");
                Console.WriteLine("0. Вихід");

                choice = int.Parse(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        string num = null;
                        do
                        {
                            Console.WriteLine("Переведення дробових чисел: 2 -> 10");
                            Console.WriteLine("Введіть дробове дійкове число у форматі 0.[дробова частина]");
                            num = Console.ReadLine();
                            if (Test(num))
                                DoBlock_1(num);
                            else
                                Console.WriteLine("Помилка: число введено неправильно. Спробуйте знову!");
                        } while (!Test(num));

                        break;
                    case 2:
                        int integer;
                        do
                        {
                            Console.WriteLine("Перетворення цілих чисел з прямого коду в додатковий при довжині\r\nрозрядної сітки 8.");
                            Console.WriteLine("Введіть ціле число. В межах -127 та 127");
                            integer = int.Parse(Console.ReadLine());
                            if (integer  >=-127 && integer<= 127)
                                DoBlock_2(integer);
                            else
                                Console.WriteLine("Помилка: число вийшло за межі. Спробуйте знову!");
                        } while (integer < -127 || integer>127 );
                        break;
                    case 0:
                        Console.WriteLine("Зараз завершимо, тільки натисніть будь ласка ще раз Enter");
                        Console.ReadLine();
                        break;
                    default:
                        Console.WriteLine("Команда ``{0}'' не розпізнана. Зробіть, будь ласка, вибір із 1, 2, 0.", choice);
                        break;
                }
            } while (choice != 0);

        }

        static bool Test(string str) 
        {
            if (str.Length < 3||str[0] != '0' || str[1] != '.')
                return false;
            for (int i = 2;i<str.Length;i++)
                if (str[i] != '0' && str[i] != '1')
                    return false;
            return true;
        }

        static void DoBlock_1(string res)
        {
            double intres = 0;
            for (int i = 2; i < res.Length; i++)
                if (res[i] != '0')
                    intres += Math.Pow(2, -(i - 1));
            Console.WriteLine("Ваше число в десятковій системі:\n" +intres);
        }

        static void DoBlock_2(int integer)
        {
            string binaryAbs = ToBinary(integer);
            if (integer < 0)
            {
                string reverse = Reverse(binaryAbs);
                string additional = Add(reverse);


                Console.WriteLine("Введене число від'ємне:");
                Console.WriteLine("Прямий: 1|" + binaryAbs);
                Console.WriteLine("Зворотній: 1|" + reverse);
                Console.WriteLine("Додатковий: 1|" + additional);
            }
            else
                Console.WriteLine("Введене число додатне:\n0|" + binaryAbs);

        }

        static string ToBinary(int num)
        {
            num = Math.Abs(num);
            StringBuilder res = new StringBuilder();
            for (int i = 0; i < 7; i++)
            {
                res.Insert(0, num % 2);
                num /= 2;
            }
            return res.ToString();
        }

        static string Reverse(string num)
        {
            StringBuilder res = new StringBuilder();
            for (int i = 0; i < 7; i++)
                res.Append( num[i] == '0' ? '1' : '0');
            return res.ToString();
        }

        static string Add(string a)
        {
            string b = "0000001";
            int beforeonon = 0;
            StringBuilder result = new StringBuilder();

            for (int i = a.Length - 1; i >= 0; i--)
            {
                int sum = (a[i] - '0') + (b[i] - '0') + beforeonon;

                result.Insert(0, sum % 2);
                beforeonon = sum / 2;
            }

            if (beforeonon > 0)
                result.Insert(0, beforeonon);

            return result.ToString();
        }
        
    }
}
