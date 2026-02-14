
//BASIC LEVEL
//• 1. Create a class Calculator and overload a method Multiply(): (Two integers, Three integers)

//using System;

//public class Calculator
//{

//    public int Multiply(int a, int b)
//    {
//        return a * b;
//    }


//    public int Multiply(int a, int b, int c)
//    {
//        return a * b * c;
//    }
//}

//public class Program
//{
//    static void Main(string[] args)
//    {
//        Calculator calc = new Calculator();

//        int result1 = calc.Multiply(4, 5);
//        int result2 = calc.Multiply(2, 3, 4);

//        Console.WriteLine("Multiplication of two integers: " + result1);
//        Console.WriteLine("Multiplication of three integers: " + result2);
//    }
//}

//2.Create a method Display() that accepts: (int, string)
//using System;

//public class Program
//{

//    public static void Display(int number, string message)
//    {
//        Console.WriteLine("Number: " + number);
//        Console.WriteLine("Message: " + message);
//    }

//    public static void Main(string[] args)
//    {
//        Display(10, "Hello World");
//    }
//}
//3.Overload a method Area() to calculate: (Area of square, Area of rectangle)

//using System;

//public class Shape
//{
//    // Method to calculate area of square
//    public int Area(int side)
//    {
//        return side * side;
//    }

//    // Overloaded method to calculate area of rectangle
//    public int Area(int length, int width)
//    {
//        return length * width;
//    }
//}

//class Program
//{
//    public static void Main(string[] args)
//    {
//        Shape shape = new Shape();

//        int squareArea = shape.Area(5);
//        int rectangleArea = shape.Area(4, 6);

//        Console.WriteLine("Area of Square: " + squareArea);
//        Console.WriteLine("Area of Rectangle: " + rectangleArea);
//    }
//}
//4.Create a method PrintDetails() that takes: (name, name and age)

//using System;

//public class Person
//{
//    // Method that takes only name
//    public void PrintDetails(string name)
//    {
//        Console.WriteLine("Name: " + name);
//    }

//    // Overloaded method that takes name and age
//    public void PrintDetails(string name, int age)
//    {
//        Console.WriteLine("Name: " + name);
//        Console.WriteLine("Age: " + age);
//    }
//}

//class Program
//{
//    public static void Main(string[] args)
//    {
//        Person person = new Person();

//        person.PrintDetails("Snehal");
//        Console.WriteLine();
//        person.PrintDetails("Gauri", 23);
//    }
//}
//5.Is method overloading possible by changing only return type? Explain with code.

