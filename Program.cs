int a = 10, b = 67;
BytPlats(ref a, ref b);
Console.WriteLine(a+ " " +b);

static void BytPlats(ref int t, ref int t2)
{
    int tal = t;
    t = t2;
    t2 = tal;
}