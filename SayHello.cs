// —игнатура: static void SayHello(string name)
//   void Ч метод ничего не возвращает, только печатает
//   string name Ч параметр-строка с именем
static void SayHello(string name)
{
    // “ело: если им€ пустое/пробельное Ч подставл€ем "гость"
    if (string.IsNullOrWhiteSpace(name))
        name = "гость";

    // ¬ыводим приветствие через интерпол€цию строк
    Console.WriteLine($"ѕривет, {name}!");
}