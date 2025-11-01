using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ConsoleApp0610
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Введите число для деления 100 на него: ");
                int a = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine(100/a);
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Ошибка: деление на ноль!");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка: нужно ввести число!");
            }

            ReadFile("C://Users//juli1//OneDrive//Рабочий стол//колледж//4 курс//Инструментальные средства разработки программного обеспечения//ConsoleApp0610//test.txt");
            try
            {
                Console.WriteLine(Divide(10, 2));
                Console.WriteLine(Divide(10, 0));
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"Произошла ошибка: {ex.Message}");
            }
            Console.ReadLine();
        }
        static void ReadFile(string filename)
        {
            try
            {
                string content = File.ReadAllText(filename);
                Console.WriteLine($"Содержимое файла:");
                Console.WriteLine(content);
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Файл отсутствует");
            }
        }
        static int Divide(int a, int b)
        {
            if (b == 0)
                throw new DivideByZeroException("Деление на ноль недопустимо!");
            return a / b;
        }
    }
}
