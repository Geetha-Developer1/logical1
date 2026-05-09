using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace logical1
{
    internal class patteren7
    {
        static void Main(String[] args)
        {
            Console.WriteLine("Enter a Number: ");
            int num=int.Parse(Console.ReadLine());
            for (int i = 1; i <= num; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    if (j == 1 || j == i || i == num)
                    {
                        Console.Write("*");
                    }
                    else
                        Console.Write(" ");

                }
                Console.WriteLine();
            }
            Console.WriteLine("\n\n\n");


            for (int i=num;i>=1;i--)
            {
                for(int j=1;j<=i;j++)
                {
                    Console.Write(" ");
                }
                for(int k=1;k<=num;k++)
                {
                    if(k==1||k==num||i==1||i==num)
                    {
                        Console.Write("*");
                    }
                    else
                        { Console.Write(" "); }
                }
                Console.WriteLine();
            }
            Console.WriteLine("\n\n\n");



            for(int i=1;i<=num;i++)
            {
                for(int j=num;j>i;j--)
                {
                    Console.Write(" ");
                }
                for(int k=1;k<=i;k++)
                {
                    if(i==1||i==num||k==i||k==1)
                    Console.Write("*");
                    else
                        { Console.Write(" "); }
                }
                Console.WriteLine();
                
            }
            Console.WriteLine("\n\n\n");


            for (int i = 1; i <= num; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    if (i == 1 || j == 1 || j == i)
                    {
                        Console.Write("*");
                    }
                    else
                    { Console.Write(" "); }
                }
                Console.WriteLine();
            }
                for(int i=num-1;i>=1;i--)
                {
                    for(int j=1;j<=i;j++)
                    {
                        if(j==1||j==i)
                    {
                        Console.Write("*");
                    }
                    else
                        { Console.Write(" "); }
                    }
                Console.WriteLine();
                }
            Console.WriteLine("\n\n\n");




            for(int i=1;i<=num;i++)
            {
                for(int k=num;k>=i;k--)
                {
                    Console.Write(" ");
                }
               for(int j=1;j<=i;j++)
                {
                    if(j==1||j==i)
                        Console.Write("*");
                    else
                        { Console.Write(" "); }
                }
                Console.WriteLine();
            }
            for (int i = 1; i <=num+1; i++)
            {
                for (int j = 1; j <= num+1; j++)
                {
                    if (j ==num+1  || j == i)
                        Console.Write("*");
                    else
                        Console.Write(" ");
                }
                Console.WriteLine();
            }
            Console.WriteLine("\n\n\n\n");


            for(int i=1;i<=num;i++)
            {
                for(int k=1;k<=i;k++)
                {
                    Console.Write(" ");
                }
                for(int j=1;j<=num;j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
            Console.WriteLine("\n\n\n\n");



           

        }
    }
}
