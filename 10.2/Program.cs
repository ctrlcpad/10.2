using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string[] names1 = new string[] {
            "mahesh", "sabnis", "manish", "sharma", "saket", "karnik" };

        string[] Names2 = new string[] {
            "suprotim", "agarwal", "vikram", "pendse", "mahesh", "mitkari" };

        HashSet<string> hSetN1 = new HashSet<string>(names1);
        Console.WriteLine("Data in First HashSet");
        foreach (var n in hSetN1)
        {
            Console.WriteLine(n);
        }
        Console.WriteLine("_________________________________________________________");

        HashSet<string> hSetN2 = new HashSet<string>(Names2);
        Console.WriteLine("Data in Second HashSet");
        foreach (var n in hSetN2)
        {
            Console.WriteLine(n);
        }
        Console.WriteLine("_________________________________________________________");

        HashSet<string> unionSet = new HashSet<string>(hSetN1);
        unionSet.UnionWith(hSetN2);
        Console.WriteLine("Data after Union");
        foreach (var n in unionSet)
        {
            Console.WriteLine(n);
        }
        Console.WriteLine("Number of items: " + unionSet.Count);
        Console.WriteLine("_________________________________________________________");

        HashSet<string> intersectSet = new HashSet<string>(hSetN1);
        intersectSet.IntersectWith(hSetN2);
        Console.WriteLine("Data after Intersection");
        foreach (var n in intersectSet)
        {
            Console.WriteLine(n);
        }
        Console.WriteLine("Number of items: " + intersectSet.Count);
        Console.WriteLine("_________________________________________________________");

        HashSet<string> diffSet = new HashSet<string>(hSetN1);
        diffSet.ExceptWith(hSetN2);
        Console.WriteLine("Data after Difference");
        foreach (var n in diffSet)
        {
            Console.WriteLine(n);
        }
        Console.WriteLine("Number of items: " + diffSet.Count);
        Console.WriteLine("_________________________________________________________");

        HashSet<string> symDiffSet = new HashSet<string>(hSetN1);
        symDiffSet.SymmetricExceptWith(hSetN2);
        Console.WriteLine("Data after Symmetric Difference");
        foreach (var n in symDiffSet)
        {
            Console.WriteLine(n);
        }
        Console.WriteLine("Number of items: " + symDiffSet.Count);
        Console.WriteLine("_________________________________________________________");
    }
}