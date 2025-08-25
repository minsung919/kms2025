using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            /*Console.WriteLine("hello c#");
            string input = Console.ReadLine();
            Console.WriteLine("you said "+input);
            string[] a = Console.ReadLine().Split();

            for (int i = 0; i < a.Length; i++)
            {
                Console.WriteLine(a[i]);
            };*/


            /*for (int i = 2;i < 10; i++)
            {
                for (int j = 1;j < 10; j++)
                {
                    Console.WriteLine(i + " x " + j + " = " + i * j + "\n");
                }
            }
            Console.WriteLine("202330403 김민성");*/



            /*int[] arr= new int[] { 2,4,8,1,5};
            for (int k = 0; k < arr.Length; k++)
            {
                Console.Write(arr[k]);
            }
            Console.WriteLine();
            for (int i = 0; i < 5; i++)
            {
                for (int j = i+1; j < 5; j++)
                {
                    if (arr[i] > arr[j])
                    {
                        int b = arr[i];
                        arr[i] = arr[j];
                        arr[j] = b;
                    }
                    else {   
                        arr[j] = arr[j];
                    }
                }
            }
            for (int k = 0; k < arr.Length; k++)
            {
                Console.Write(arr[k]);
            }*/


            

            Console.Write("inch 단위 입력: ");
            double inch = double.Parse(Console.ReadLine());
            Console.WriteLine(inch + "inch는 " + (inch * 2.54) + "cm입니다.");

            Console.Write("kg 단위 입력: ");
            double kg = double.Parse(Console.ReadLine());
            Console.WriteLine(kg + "kg은 " + (kg * 2.20462262) + "pound입니다.");

            Console.Write("원의 반지름 입력: ");
            double radius = double.Parse(Console.ReadLine());
            Console.WriteLine("원의 둘레: " + (2 * 3.14 * radius));
            Console.WriteLine("원의 넓이: " + (3.14 * radius * radius));




        }
    }
}
