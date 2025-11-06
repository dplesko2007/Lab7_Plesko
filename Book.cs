using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab7_Plesko
{
    public class Book
    {
        public string Title;
        public string Author;
        public int Year;
        public bool IsAvailable;

        public Book()
        {
            this.Title = "Неизвестно";
            this.Author = "Неизвестен";
            this.Year = 0;
            this.IsAvailable = false;
        }

        public Book(string title, string author, int year, bool isAvailable)
        {
            this.Title = title;
            this.Author = author;
            this.Year = year;
            this.IsAvailable = isAvailable;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Название: {this.Title}, Автор: {this.Author}, Год: {this.Year}, Доступна: {(this.IsAvailable ? "Да" : "Нет")}");
        }
    }
}
