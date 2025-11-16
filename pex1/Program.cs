using System;
using System.Collections.Generic;

namespace pex1
{
    public class Program
    {
        public static bool Main()
        { 
            int N;
            int M;
            while (true)
            {
                Console.WriteLine("lotfan adad-e ebtday baze ra vared konid :");
                string input1 = Console.ReadLine()!;
                Console.WriteLine("lotfan adad-e enthay baze ra vared konid :");
                string input2 = Console.ReadLine()!;
                if (int.TryParse(input1, out N) && int.TryParse(input2, out M))
                {
                    int n = Math.Min(N, M);
                    int m = Math.Max(N, M);
                    while (true)
                    {
                        Console.WriteLine("yeki az mavared zir ra entekhab kon:");
                        Console.WriteLine("1-Zoj or Faard.  2-Aval.  3-Kamel.    4-Aynei.  5-aadad-e jadid.");
                        string input = Console.ReadLine()!;
                        if (input =="5")
                        {
                            return false;
                        }
                        if (int.TryParse(input, out int Choice))
                        {
                           
                            switch (Choice)
                            {
                                case 1:
                                    Console.WriteLine($"aadad-e zojor fard beyn-e {n} &  {m} :");
                                    for (int t = n; t <= m; t++)
                                    {
                                        if (t % 2 == 0) { Console.WriteLine($"{t}:Zoj"); }
                                        else { Console.WriteLine($"{t}:Fard"); }
                                    }
                                    break;

                                case 2:
                                    Console.WriteLine($"aadad-e aval beyn-e {n} &  {m} :");
                                    for (int t = n; t <= m; t++)
                                    {
                                        if (IsP(t)) { Console.WriteLine($"{t}"); }
                                    }
                                    break;

                                case 3:
                                    Console.WriteLine($"aadad-e kamel beyn-e {n} &  {m} :");
                                    for (int t = n; t <= m; t++)
                                    {
                                        if (IsKml(t)) { Console.WriteLine($"{t}"); }
                                    }
                                    break;

                                case 4:
                                    Console.WriteLine($"aadad-e aynei beyn-e {n} &  {m} :");
                                    for (int t = n; t <= m; t++)
                                    {
                                        if (IsAynei(t)) { Console.WriteLine($"{t}"); }
                                    }
                                    break;                                    

                                default:
                                    { Console.WriteLine("adad voroudi bayad 1 ta 4 bashad :"); }
                                    continue;
                            }
                        }
                        else
                        {
                            Console.WriteLine("voroudi bayad adad bashad;");
                        }
                    }                   
                }
                else
                {
                    Console.WriteLine("Erorr... ; lotffan do adad sahih vared konid:");
                }             
            }
                static bool IsP(int n)
                {
                    if (n < 2) { return false; }

                    for (int i = 2; i * i <= n; i++)
                    {
                        if (n % i == 0)
                        {
                            return false;
                        }
                    }
                    return true;
                }
                static bool IsAynei(int n)
                {
                    int org = n;
                    int rev = 0;
                    while (n > 0)
                    {
                        int dgt = n % 10;
                        rev = rev * 10 + dgt;
                        n /= 10;
                    }
                    if (org == rev) { return true; }
                    else { return false; }
                }
                static bool IsKml(int n)
                {
                    if (n <= 1) { return false; }
                    int sum = 0;
                    for (int i = 1; i <= n / 2; i++)
                    {
                        if (n % i == 0)
                        {
                            sum += i;
                        }
                    }
                    if (sum == n) { return true; }
                    else { return false; }
                }
            
        }
    }
}
