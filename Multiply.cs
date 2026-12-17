using System;

namespace PCclub
{
    // Класс-функция умножения
    public class Multiply
    {
        public int Calculate(int a, int b)
        {
            checked { return a * b; }
        }
    }
}