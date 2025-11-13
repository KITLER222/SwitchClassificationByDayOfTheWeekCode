using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwitchClassificationByDayOfTheWeekCode
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите день недели (1-7)");
            int d = int.Parse(Console.ReadLine());

            switch (d) 
            {
                case 1:
                case 2:
                case 3:
                case 4:
                case 5:
                    Console.WriteLine("Рабочи день");
                    break;
                case 6:
                case 7:
                    Console.WriteLine("Выходной");
                    break;
                default:
                    Console.WriteLine("Ошибка");
                    break;
            }
        }
    }
}
