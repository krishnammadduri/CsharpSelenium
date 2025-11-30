using System;
using System.Collections;
ArrayList a = new ArrayList();
a.Add("hello");
a.Add("madduri");
a.Add("krishnam");

foreach(String item in a)
{
    Console.WriteLine(item);
}

Console.WriteLine(a.Contains("madduri"));

a.Sort();
Console.WriteLine("After Sorting");
foreach (String b in a)
{
    Console.WriteLine(b);
}