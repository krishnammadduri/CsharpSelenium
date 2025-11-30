using System;

String[] a = { "hello", "krishnam", "madduri" };
int[] b = { 45, 67, 89 };
String[] c = new string[3];
c[0] = "hello";
c[1] = "krish";
c[2] = "madduri";

for (int i = 0; i < a.Length; i++)
{
    Console.WriteLine(a[i]);
    if (a[i] == "krishnam")
    {
        Console.WriteLine($"{a[i]} is found");
    }
}