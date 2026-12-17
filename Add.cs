using System;

namespace PCclub
{
	//  ласс-функци€ сложени€
	public class Add
	{
		// —игнатура: public int Calculate(int a, int b)
		//   public  Ч метод доступен из других классов
		//   int     Ч возвращает целое число
		//   Calculate Ч им€ метода (не совпадает с именем класса, чтобы не было ошибки)
		//   (int a, int b) Ч два входных параметра
		public int Calculate(int a, int b)
		{
			// “ело метода: складываем a и b и возвращаем результат.
			// checked Ч включает проверку переполнени€.
			checked { return a + b; }
			// ромчик бобрик
			// бобрик хватит руинить
		}
	}
}