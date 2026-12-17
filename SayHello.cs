static void SayHello(string name)
{
    if (string.IsNullOrWhiteSpace(name))
        name = "гость";                       // значение по умолчанию

    Console.WriteLine($"Привет, {name}!");
}