using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

//Создание и запись в файл



namespace _19._01._2026
{
    class Program
    {
        static void Main(string[] args)
        {
            //1 действие согласно алгоритму в тетради: указываем имя файла, создастся в той же папке, в которой лежит программа
            string fileName = "Приветствие.txt";

            //используем конструкцию using, которая автоматически закроет поток
            using(StreamWriter writer = new StreamWriter(fileName))
            {
                //записали первую строку
                writer.WriteLine("Привет Мир! Это мой первый файл в с#");
                //записываем вторую строку с текущей датой
                writer.WriteLine($"Файл создан: {DateTime.Now}");

                //записываем 3 строку без перехода на новую
                writer.Write("Этот текст ");
                writer.Write("будет записан на одной строке");

                //выведем пользователю сообщение, что все успешно записано
                Console.WriteLine("Данные успешно записаны");
            }
            // после выхода из блока using поток автоматически закроется
            // данные гарантиравнно записаны на диск
        }
    }
}
