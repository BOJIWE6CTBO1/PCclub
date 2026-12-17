static bool IsEven(int number)
{
	// В C# -4 % 2 == 0, поэтому проверка корректна и для отрицательных
	return number % 2 == 0;
}