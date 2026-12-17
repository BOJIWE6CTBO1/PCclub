// Сигнатура: static int Subtract(int a, int b)
//   возвращает разность двух целых чисел
static int Subtract(int a, int b)
{
	// Тело: вычисляем a - b с проверкой переполнения
	checked { return a - b; }
}