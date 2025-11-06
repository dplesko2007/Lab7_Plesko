using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab7_Plesko
{
    public class Student
    {
        public string? name;
        public int age;
        public string? group;

        public Student()
        {
            this.name = "Неизвестно";
            this.age = 18;
            this.group = "Неизвестно";
        }

        public Student(string name)
        {
            this.name = name;
            this.age = 18;
            this.group = "Неизвестно";
        }

        public Student(string name, int age)
        {
            this.name = name;
            this.age = age;
            this.group = "Неизвестно";
        }

        public Student(string name, int age, string group)
        {
            this.name = name;
            this.age = age;
            this.group = group;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Имя: {this.name}, Возраст: {this.age}, Группа: {this.group}");
        }

        public bool IsAdult()
        {
            return this.age >= 18;
        }
    }
}
