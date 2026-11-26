using System;
using LibraryLib;

namespace VasilevaTest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //создаем объект библиотеки
            var lib = new LibraryFunctions();

            //проверка названия библиотеки
            Console.WriteLine("название библиотеки");
            Console.WriteLine(lib.GetLibraryName());

            //проверка вывода главного библиотекаря
            Console.WriteLine("\nглавный библиотекарь");
            Console.WriteLine(lib.GetChiefLibrarian());

            //проверка вывода списка сотрудников
            Console.WriteLine("\nсписок сотрудников");
            foreach (var s in lib.GetStaff())
                Console.WriteLine(s);

            //проверка добавления нового сотрудника
            Console.WriteLine("\nдобавление сотрудника");
            lib.AddStaff("Смирнов А.А.");
            Console.WriteLine("добавлен: Смирнов А.А.");
            foreach (var s in lib.GetStaff())
                Console.WriteLine(s);

            //проверка смены главного библиотекаря (успешно)
            Console.WriteLine("\nсмена главного библиотекаря");
            bool ok = lib.SetChiefLibrarian("Петров П.С.");
            Console.WriteLine($"SetChiefLibrarian(\"Петров П.С.\") => {ok}");
            Console.WriteLine($"новый главный библиотекарь: {lib.GetChiefLibrarian()}");

            //проверка смены главного библиотекаря (неуспешно, так как ФИО нет в списке)
            bool fail = lib.SetChiefLibrarian("Неизвестный В.В.");
            Console.WriteLine($"SetChiefLibrarian(\"Неизвестный В.В.\") => {fail}");

            //проверка генерации кодов книг
            Console.WriteLine("\nгенерация кода книги");
            var rnd = new Random();
            Console.WriteLine(lib.GenerateBookCode("FIC", rnd.Next(1000, 9999)));
            Console.WriteLine(lib.GenerateBookCode("SCI", rnd.Next(1000, 9999)));
            Console.WriteLine(lib.GenerateBookCode("HIS", rnd.Next(1000, 9999)));

            //завершение работы программы
            Console.WriteLine("\nготово. нажмите enter...");
            Console.ReadLine();
        }
    }
}