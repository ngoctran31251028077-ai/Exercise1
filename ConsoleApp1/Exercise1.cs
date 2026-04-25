using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class Exercise1
    {
        /*
         1. to Add / Sum Two Numbers.

2. to Swap Values of Two Variables.

3. to Multiply two Floating Point Numbers

4. to convert feet to meter

5. to convert Celsius to Fahrenheit and vice versa

6. to find the Size of data types

7. to Print ASCII Value (tip: read character, print number of this char)

8. to Calculate Area of Circle

9. to Calculate Area of Square

10. to convert days to years, weeks and days
         */


            private static void Main(string[] args)
            {
                Console.WriteLine("Hello, World!");

                // 1. to Add / Sum Two Numbers.
                int sum = 10 + 6;
                Console.WriteLine("10 + 6 = " + sum);

                // 2. to Swap Values of Two Variables.
                int b = 5, c = 10;
                Console.WriteLine($"Before swapping: b = {b}, c = {c}");
                int temp = b;
                b = c;
                c = temp;
                Console.WriteLine("After swapping: b = " + b + ", c = " + c);

                //3. to Multiply two Floating Point Numbers
                float f1 = 5.5f, f2 = 2.3f;
                float product = f1 * f2;
                Console.WriteLine(("{0} * {1} = {2}"), f1, f2, product);
                Console.WriteLine($"{f1} * {f2} = {product}");

                //4. to convert feet to meter
                float feet = 10.0f;
                float resultFeetToMeter = feet * 0.3048f;
                Console.WriteLine($"{feet} feet = {resultFeetToMeter} meters");

                //5. to convert Celsius to Fahrenheit and vice versa
                float celsius = 25.0f;
                float fahrenheit = (celsius * 9 / 5) + 32;
                Console.WriteLine($"{celsius} °C = {fahrenheit} °F");

                //6. to find the Size of data types
                Console.WriteLine($"Kich thuoc cua bool   : {sizeof(bool)} byte");
                Console.WriteLine($"Kich thuoc cua char   : {sizeof(char)} bytes");
                Console.WriteLine($"Kich thuoc cua int    : {sizeof(int)} bytes");
                Console.WriteLine($"Kich thuoc cua long   : {sizeof(long)} bytes");
                Console.WriteLine($"Kich thuoc cua float  : {sizeof(float)} bytes");
                Console.WriteLine($"Kich thuoc cua double : {sizeof(double)} bytes");
                Console.WriteLine($"Kich thuoc cua decimal: {sizeof(decimal)} bytes");

                Console.ReadKey();

                //7. to Print ASCII Value (tip: read character, print number of this char)
                char ch = 'A';

                int ascii = (int)ch;

                Console.WriteLine($"Ky tu: {ch}");
                Console.WriteLine($"ASCII = {ascii}");

            //8. to Calculate Area of Circle
            double r = 5.5;

            double circleArea = Math.PI * r * r;

            Console.WriteLine($"Ban kinh r = {r}");
            Console.WriteLine($"Dien tich = {circleArea}");

            //9. to Calculate Area of Square
            double squareSide = 12.5; 
            double squareArea = squareSide * squareSide;

            Console.WriteLine($"Canh hinh vuong a la: {squareSide}");
            Console.WriteLine($"Dien tich hinh vuong = {squareArea}");

            //10. to convert days to years, weeks and days
            int days = 400; // Gán giá trị cụ thể thay vì nhập

            int years = days / 365;
            int weeks = (days % 365) / 7;
            int remainingDays = (days % 365) % 7;

            Console.WriteLine($"So ngay ban dau: {days}");
            Console.WriteLine($"Ket qua: {years} Nam, {weeks} Tuan, {remainingDays} Ngay");


        }
    }



    }
