// Сигнатура: static bool IsEven(int number)
//   bool — возвращает true/false
//   int number — проверяемое число
static bool IsEven(int number)
{
	// Тело: число чётное, если остаток от деления на 2 равен 0.
	// Работает и для отрицательных чисел (например, -4 % 2 == 0).
	return number % 2 == 0;
}