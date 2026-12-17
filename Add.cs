static int Add(int a, int b)
{
	checked { return a + b; }   // кинет исключение при переполнении
}