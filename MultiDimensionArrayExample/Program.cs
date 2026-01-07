using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace MultiDimensionArrayExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
//Synatx:Datatype[,] arrayname = new datatype[Row Size, Column Size]
            int r, c, i, j;
            Console.WriteLine("enter row size,column size values");
            r = int.Parse(Console.ReadLine());
            c = int.Parse(Console.ReadLine());
            int[,] a = new int[r, c];
            //int[,] a = new int[3, 3];
            Console.WriteLine("enter array elements");
            for (i = 0; i < r; i++) // 3 , 3
           //for (i = 0; i < 3; i++) //After entering row size this loop will look like this
            { //a[0,0] a[0,1]
                for (j = 0; j < c; j++)
                // for (j = 0; j < 3; j++) //After entering column size this loop will look like this
                {
                    a[i, j] = int.Parse(Console.ReadLine());
                }
            }
            //int[,] arr = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } }; here arary values contructed
            Console.WriteLine("entered array elements are");
            for (i = 0; i < r; i++)
            {
                for (j = 0; j < c; j++)
                {
                    Console.Write(a[i, j] + " "); //for printing rows
                }
                Console.WriteLine(); // new line at each row
            }
            Console.ReadLine();
        }
    }
}
