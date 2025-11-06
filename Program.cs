namespace Lab7_Plesko
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //    Student danil = new Student();
            //    danil.name = "Denis";
            //    danil.age = 18;
            //    danil.group = "ISP-231";
            //    danil.PrintInfo();
            //    Console.WriteLine($"Студент {danil.name} совершеннолетний: {danil.IsAdult()}");

            //    Car myCar = new Car();
            //    myCar.model = "Toyota";
            //    Console.WriteLine($"Модель: {myCar.model}");
            //    myCar.Accelerate(20);

            //    Player player = new Player();
            //    player.TakeDamage(34);
            //    Console.WriteLine($"Осталось здоровья: {player.GetHealth()}");

            //    Television tv = new Television();
            //    tv.SetVolume(50);
            //    tv.SetVolume(150);

            //    BankAccount bankAccount = new BankAccount();
            //    bankAccount.Deposit(50);
            //    bankAccount.Withdraw(23);

            //    Student anton = new Student();
            //    anton.PrintInfo();

            //    Student student1 = new Student("Анна");
            //    Student student2 = new Student("Иван", 20);
            //    Student student3 = new Student("Мария", 19, "ISP-232");

            //    student1.PrintInfo();
            //    student2.PrintInfo();
            //    student3.PrintInfo();

            //    Person bob = new Person(68);
            //    bob.CheckAge();

            //    Person tom = new Person(37);
            //    tom.CheckAge();

            //    Console.WriteLine(Person.retirementAge);

            //    Person.retirementAge = 67;

            //    Person alice = new Person(40);
            //    alice.CheckAge();

            //    Console.WriteLine("Введите количество карт для выбора: ");
            //    string? line = Console.ReadLine();

            //    if (int.TryParse(line, out int numberOfCards))
            //    {
            //        foreach (string card in CardPicker.PickSomeCards(numberOfCards))
            //        {
            //            Console.WriteLine(card);
            //        }
            //    }
            //    else
            //    {
            //        Console.WriteLine("Введите корректное число.");
            //    }
            //}

            //Домашнее задание
            Console.WriteLine("Задание1");
            Book book1 = new Book();
            Book book2 = new Book("Война и мир", "Толстой", 1869, true);
            book1.PrintInfo();
            book2.PrintInfo();

            Console.WriteLine("Задание2");
            BankAccount account = new BankAccount("123456789");
            account.Deposit(1000);
            account.Withdraw(500);
            account.PrintBalance();

            Console.WriteLine("Задание3");
            Car car = new Car("Tesla Model S", 250);
            car.Accelerate(120);
            car.PrintSpeed();
            car.Brake();
            car.PrintSpeed();

            Console.WriteLine("Задание4");
            Dice dice6 = new Dice();
            Dice dice12 = new Dice(12);
            Console.Write("6-гранный кубик: ");
            for (int i = 0; i < 3; i++) Console.Write(dice6.Roll() + " ");
            Console.WriteLine();
            Console.Write("12-гранный кубик: ");
            for (int i = 0; i < 3; i++) Console.Write(dice12.Roll() + " ");
            Console.WriteLine();

            Console.WriteLine("Задание5");
            Character warrior = new Character(100, 20);
            Character mage = new Character(60, 100);
            Character archer = new Character(80, 40);
            warrior.Attack();
            mage.Attack();
            archer.Attack();
        }
    }
    
}
