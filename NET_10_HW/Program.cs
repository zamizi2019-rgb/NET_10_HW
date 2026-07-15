//ex1
int[] arr1 = { 5, 7, 14, 20, 26 };
ARRAY array1 = new ARRAY(arr1);
array1.Show();
array1.Show("Test message");
Console.WriteLine();
//ex2
int[] arr2 = { 5, 7, 14, 20, 26 };
ARRAY array2 = new ARRAY(arr2);
array2.Show();
Console.WriteLine("Max: " + array2.Max());
Console.WriteLine("Min: " + array2.Min());
Console.WriteLine("Average: " + array2.Average());
Console.WriteLine("Search 7: " + array2.Search(7));
Console.WriteLine("Search 67: " + array2.Search(67));
Console.WriteLine();
//ex3
int[] numbers = { 7, 2, 9, 4, 1, 6 };
ARRAY array = new ARRAY(numbers);
array.Show("Original array:");
Console.WriteLine();
array.SortAsc();
array.Show("Sorted ascending:");
Console.WriteLine();
array.SortDesc();
array.Show("Sorted descending:");
Console.WriteLine();
array.SortByParam(true);
array.Show("SortByParam(true):");
Console.WriteLine();
array.SortByParam(false);
array.Show("SortByParam(false):");
Console.WriteLine();
//ex4
Circle circle = new Circle(5);
Rectangle rectangle = new Rectangle(4, 6);
Triangle triangle = new Triangle(3, 4, 5);
Console.WriteLine("Circle");
Console.WriteLine("Area: " + circle.CalculateArea());
Console.WriteLine("Perimeter: " + circle.CalculatePerimeter());
Console.WriteLine("Rectangle");
Console.WriteLine("Area: " + rectangle.CalculateArea());
Console.WriteLine("Perimeter: " + rectangle.CalculatePerimeter());
Console.WriteLine("Triangle");
Console.WriteLine("Area: " + triangle.CalculateArea());
Console.WriteLine("Perimeter: " + triangle.CalculatePerimeter());
Console.WriteLine();
//ex5
Car car = new Car();
car.StartEngine();
car.Drive();
car.StopEngine();
Console.WriteLine();
Motorcycle motorcycle = new Motorcycle();
motorcycle.StartEngine();
motorcycle.Drive();
motorcycle.StopEngine();
interface Ioutput
{
    void Show();
    void Show(string info);
}
//class ARRAY : Ioutput
//{
//    private int[] arr;
//    public ARRAY(int[] arr)
//    {
//        this.arr = arr;
//    }
//    public void Show()
//    {
//        Console.WriteLine("Array elements:");
//        foreach (var item in arr)
//        {
//            Console.Write(item + " ");
//        }
//        Console.WriteLine();
//    }
//    public void Show(string info)
//    {
//        Show();
//        Console.WriteLine(info);
//    }
//}



interface Imath
{
    int Max();
    int Min();
    float Average();
    bool Search(int ValueToSearch);
}
//class ARRAY : Ioutput, Imath
//{
//    private int[] arr;
//    public ARRAY(int[] arr)
//    {
//        this.arr = arr;
//    }
//    public void Show()
//    {
//        Console.WriteLine("Array elements:");
//        foreach (var item in arr)
//        {
//            Console.Write(item + " ");
//        }
//        Console.WriteLine();
//    }
//    public void Show(string info)
//    {
//        Show();
//        Console.WriteLine(info);
//    }
//    public int Max()
//    {
//        int max = arr[0];
//        foreach (var item in arr)
//        {
//            if (item > max)
//            {
//                max = item;
//            }
//        }
//        return max;
//    }
//    public int Min()
//    {
//        int min = arr[0];
//        foreach (var item in arr)
//        {
//            if (item < min)
//            {
//                min = item;
//            }
//        }
//        return min;
//    }
//    public float Average()
//    {
//        int sum = 0;
//        int count=0;
//        foreach (var item in arr)
//        {
//            sum += item;
//        }
//        foreach (var item in arr)
//        {
//            count++;
//        }
//        return (float)sum / count;
//    }
//    public bool Search(int ValueToSearch)
//    {
//        foreach (var item in arr)
//        {
//            if (item == ValueToSearch)
//            {
//                return true;
//            }
//        }
//        return false;
//    }
//}

interface Isort
{
    void SortAsc();
    void SortDesc();
    void SortByParam(bool isAsc);
}
class ARRAY : Ioutput, Imath, Isort
{
    private int[] arr;
    public ARRAY(int[] arr)
    {
        this.arr = arr;
    }
    public void Show()
    {
        Console.WriteLine("Array elements:");
        foreach (var item in arr)
        {
            Console.Write(item + " ");
        }
        Console.WriteLine();
    }
    public void Show(string info)
    {
        Console.WriteLine(info);
        Show();
    }
    public int Max()
    {
        int max = arr[0];
        foreach (var item in arr)
        {
            if (item > max)
            {
                max = item;
            }
        }
        return max;
    }
    public int Min()
    {
        int min = arr[0];
        foreach (var item in arr)
        {
            if (item < min)
            {
                min = item;
            }
        }
        return min;
    }
    public float Average()
    {
        int sum = 0;
        int count = 0;
        foreach (var item in arr)
        {
            sum += item;
        }
        foreach (var item in arr)
        {
            count++;
        }
        return (float)sum / count;
    }
    public bool Search(int ValueToSearch)
    {
        foreach (var item in arr)
        {
            if (item == ValueToSearch)
            {
                return true;
            }
        }
        return false;
    }
    public void SortAsc()
    {
        foreach (var item in arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                if (arr[i] > arr[i + 1])
                {
                    int temp = arr[i];
                    arr[i] = arr[i + 1];
                    arr[i + 1] = temp;
                }
            }
        }
    }
    public void SortDesc()
    {
        foreach (var item in arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                if (arr[i] < arr[i + 1])
                {
                    int temp = arr[i];
                    arr[i] = arr[i + 1];
                    arr[i + 1] = temp;
                }
            }
        }
    }
    public void SortByParam(bool isAsc)
    {
        if (isAsc)
        {
            SortAsc();
        }
        else
        {
            SortDesc();
        }
    }
}


interface Ishape
{
    double CalculateArea();
    double CalculatePerimeter();
}
class Circle : Ishape
{
    private double Radius;
    public Circle(double radius)
    {
        Radius = radius;
    }
    public double CalculateArea()
    {
        return 3.14 * Radius * Radius;
    }
    public double CalculatePerimeter()
    {
        return 2 * 3.14 * Radius;
    }
}
class Rectangle : Ishape
{
    private double Length;
    private double Width;
    public Rectangle(double length, double width)
    {
        Length = length;
        Width = width;
    }
    public double CalculateArea()
    {
        return Length * Width;
    }
    public double CalculatePerimeter()
    {
        return 2 * (Length + Width);
    }
}
class Triangle : Ishape
{
    private double A;
    private double B;
    private double C;
    public Triangle(double a, double b, double c)
    {
        A = a;
        B = b;
        C = c;
    }
    public double CalculateArea()
    {
        double s = (A + B + C) / 2;
        return Math.Pow((s * (s - A) * (s - B) * (s - C)), 0.5);
    }
    public double CalculatePerimeter()
    {
        return A + B + C;
    }
}


interface Idrivable
{
    void StartEngine();
    void StopEngine();
    void Drive();
}
class Car : Idrivable
{
    public void StartEngine()
    {
        Console.WriteLine("Car engine started.");
    }
    public void StopEngine()
    {
        Console.WriteLine("Car engine stopped.");
    }
    public void Drive()
    {
        Console.WriteLine("Car is driving.");
    }
}
class Motorcycle : Idrivable
{
    public void StartEngine()
    {
        Console.WriteLine("Motorcycle engine started.");
    }
    public void StopEngine()
    {
        Console.WriteLine("Motorcycle engine stopped.");
    }
    public void Drive()
    {
        Console.WriteLine("Motorcycle is driving.");
    }
}
