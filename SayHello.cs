using System;

namespace PCclub
{
    //  ласс-функци€ приветстви€
    public class SayHello
    {
        // —игнатура: public void Print(string name)
        //   void Ч ничего не возвращает, только печатает
        //   string name Ч им€ дл€ приветстви€
        public void Print(string name)
        {
            // ќбработка: если им€ пустое Ч подставл€ем "гость"
            if (string.IsNullOrWhiteSpace(name))
                name = "гость";

            // ¬ывод приветстви€
            Console.WriteLine($"ѕривет, {name}!");
        }
    }
}