// Сигнатура: static int Multiply(int a, int b)
//   возвращает произведение двух целых чисел
static int Multiply(int a, int b)
{
    // Тело: перемножаем a и b с проверкой переполнения
    checked { return a * b; }
}