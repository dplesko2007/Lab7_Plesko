using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab7_Plesko
{
    public class Car
    {
        public string? model;
        private int _currentSpeed;
        protected string? engineType;
        public int MaxSpeed;

        public Car(string model, int maxSpeed)
        {
            this.model = model;
            this.MaxSpeed = maxSpeed;
            this._currentSpeed = 0;
        }

        public void Accelerate(int delta)
        {
            if (this._currentSpeed + delta <= this.MaxSpeed)
            {
                this._currentSpeed += delta;
            }
            else
            {
                this._currentSpeed = this.MaxSpeed;
            }
            Console.WriteLine($"Текущая скорость: {this._currentSpeed} км/ч");
        }

        public void Brake()
        {
            this._currentSpeed = 0;
            Console.WriteLine("Автомобиль остановлен");
        }

        public void PrintSpeed()
        {
            Console.WriteLine($"Модель: {this.model}, Текущая скорость: {this._currentSpeed} км/ч");
        }

        private void CheckEngine()
        {
            Console.WriteLine("Проверка двигателя...");
        }

        protected void SetEngine(string type)
        {
            engineType = type;
        }
    }
}
