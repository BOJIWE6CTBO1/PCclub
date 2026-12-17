using System;

namespace PCclub
{
	// Класс-функция вычитания
	public class Subtract
	{
		public int Calculate(int a, int b)
		{
			checked { return a - b; }
		}
	}
}