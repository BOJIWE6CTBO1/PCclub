using System;

namespace PCclub
{
    class Program
    {
        static void Main()
        {
            // Создаём объекты классов
            var add = new Add();
            var subtract = new Subtract();
            var multiply = new Multiply();
            var hello = new SayHello();
            var even = new IsEven();

            // Вызываем методы
            Console.WriteLine("5 + 3 = " + add.Calculate(5, 3));
            Console.WriteLine("10 - 4 = " + subtract.Calculate(10, 4));
            Console.WriteLine("6 * 7 = " + multiply.Calculate(6, 7));

            hello.Print("Мир");
            hello.Print("");   // сработает обработка

            Console.WriteLine("8 чётное? " + even.Check(8));
            Console.WriteLine("-4 чётное? " + even.Check(-4));
        }
    }
}