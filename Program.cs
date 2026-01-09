//Task1
// void rec(int n, int k)
// {

//     if (n < k)
//     {
//         return;
//     }
//     Console.Write($"{k} ");
//     rec(n,k+1);
// }
// int n=int.Parse(Console.ReadLine());
// int k=1;
// rec(n,k);

//Task2
// void rec(int n, int k)
// {

//     if (n < k)
//     {
//         return;
//     }
//     Console.Write($"{n} ");
//     rec(n-1,k);
// }
// int n=int.Parse(Console.ReadLine());
// int k=1;
// rec(n,k);

//Task3
// int Sum(int n)
// {

//     if (n ==0)
//     {
//         return 0;
//     }
//     return n+Sum(n-1);
    
// }
// int n=int.Parse(Console.ReadLine());
// System.Console.WriteLine(Sum(n));

//Task4
// void nishon(int n)
// {
//     if (n == 0)
//     {
//         return;
//     }
//     nishon(n/10);
//     Console.Write(n%10+ " ");
// }
// int a=Convert.ToInt32(Console.ReadLine());
// nishon(a);

//Task5
// int shum(int n)
// {
//     if (n <= 0)
//     {
//         return 0;
//     }
//     return 1+shum(n/10);
// }
// int n=Convert.ToInt32(Console.ReadLine());
// System.Console.WriteLine(shum(n));

void even(int a, int b)
{
    if (a > b)
    {
        return;
    }
    if (a % 2 == 0)
    {
        Console.Write(a+" ");
    }
    even(a+1,b);
}
void odd(int a, int b)
{
    if (a > b)
    {
        return;
    }
    if (a % 2 != 0)
    {
        Console.Write(a+" ");
    }
    odd(a+1,b);
}
int a=Convert.ToInt32(Console.ReadLine());
int b=Convert.ToInt32(Console.ReadLine());
Console.Write($"All even numbers from {a} to {b} are : ");
even(a,b);
Console.Write($"All odd numbers from {a} to {b} are : ");
odd(a,b);