// Assignment 5 - C# (Functions, Enum and Struct)
// Functions questions:        F1 ... F8
// Enum and Struct questions:  E1 ... E7
// Run the program, then type the task code you want to run (0 to exit).

while (true)
{
    Console.Write("\nEnter task code (F1-F8 = Functions, E1-E7 = Enum & Struct, 0 = exit): ");
    string choice = Console.ReadLine()!.Trim().ToUpper();

    if (choice == "0") break;

    Console.WriteLine($"--- {choice} ---");
    switch (choice)
    {
        case "F1": Function1(); break;
        case "F2": Function2(); break;
        case "F3": Function3(); break;
        case "F4": Function4(); break;
        case "F5": Function5(); break;
        case "F6": Function6(); break;
        case "F7": Function7(); break;
        case "F8": Function8(); break;
        case "E1": EnumStruct1(); break;
        case "E2": EnumStruct2(); break;
        case "E3": EnumStruct3(); break;
        case "E4": EnumStruct4(); break;
        case "E5": EnumStruct5(); break;
        case "E6": EnumStruct6(); break;
        case "E7": EnumStruct7(); break;
        default: Console.WriteLine("No such task."); break;
    }
}

// ---------------------------------------------------------------
// Helper methods
// ---------------------------------------------------------------

static int ReadInt(string prompt)
{
    Console.Write(prompt);
    return int.Parse(Console.ReadLine()!);
}

static double ReadDouble(string prompt)
{
    Console.Write(prompt);
    return double.Parse(Console.ReadLine()!);
}

static int[] ReadArray(string name)
{
    int size;
    do
    {
        size = ReadInt($"Enter size of {name}: ");
    } while (size <= 0);

    int[] arr = new int[size];
    for (int i = 0; i < size; i++)
    {
        arr[i] = ReadInt($"{name}[{i}] = ");
    }
    return arr;
}

// ===============================================================
// PART 1: FUNCTIONS
// ===============================================================

// F1- Value type parameters: by value vs by reference
static void Function1()
{
    // By value: the function gets a COPY of the value, so the original variable is NOT changed.
    // By reference (ref): the function works on the original variable itself, so it IS changed.
    int a = 10;
    IncrementByValue(a);
    Console.WriteLine("After IncrementByValue: a = " + a);   // 10 (not changed)

    int b = 10;
    IncrementByRef(ref b);
    Console.WriteLine("After IncrementByRef:   b = " + b);   // 11 (changed)
}

static void IncrementByValue(int number)
{
    number++;
    Console.WriteLine("Inside IncrementByValue: number = " + number);
}

static void IncrementByRef(ref int number)
{
    number++;
    Console.WriteLine("Inside IncrementByRef:   number = " + number);
}

// F2- Reference type parameters: by value vs by reference
static void Function2()
{
    // By value: the function gets a copy of the REFERENCE (both point to the same object).
    //   - Changing the object's data is visible to the caller.
    //   - Making the parameter point to a new object is NOT visible to the caller.
    // By reference (ref): the function gets the caller's reference itself,
    //   so making it point to a new object IS visible to the caller.
    Student s = new Student { Name = "Ahmed" };
    Console.WriteLine("Original:                  " + s.Name);

    ModifyByValue(s);
    Console.WriteLine("After ModifyByValue:       " + s.Name);   // Modified (object data changed)

    ReassignByValue(s);
    Console.WriteLine("After ReassignByValue:     " + s.Name);   // Modified (still the old object)

    ReassignByRef(ref s);
    Console.WriteLine("After ReassignByRef:       " + s.Name);   // New Student (caller now points to the new object)
}

static void ModifyByValue(Student student)
{
    student.Name = "Modified";
}

static void ReassignByValue(Student student)
{
    student = new Student { Name = "New Student" };
}

static void ReassignByRef(ref Student student)
{
    student = new Student { Name = "New Student" };
}

// F3- Function with 4 parameters: two numbers + two out parameters (sum and difference)
static void Function3()
{
    int a = ReadInt("Enter first number: ");
    int b = ReadInt("Enter second number: ");

    SumAndSubtract(a, b, out int sum, out int difference);

    Console.WriteLine($"{a} + {b} = {sum}");
    Console.WriteLine($"{a} - {b} = {difference}");
}

static void SumAndSubtract(int x, int y, out int sum, out int difference)
{
    sum = x + y;
    difference = x - y;
}

// F4- Sum of the digits of a number
static void Function4()
{
    int n = ReadInt("Enter a number: ");
    Console.WriteLine($"The sum of the digits of the number {n} is: {SumOfDigits(n)}");
}

static int SumOfDigits(int number)
{
    number = Math.Abs(number);
    int sum = 0;
    while (number > 0)
    {
        sum += number % 10;
        number /= 10;
    }
    return sum;
}

// F5- IsPrime
static void Function5()
{
    int n = ReadInt("Enter a number: ");
    if (IsPrime(n))
        Console.WriteLine($"{n} is a prime number.");
    else
        Console.WriteLine($"{n} is not a prime number.");
}

static bool IsPrime(int number)
{
    if (number < 2) return false;
    for (int i = 2; i * i <= number; i++)
    {
        if (number % i == 0) return false;
    }
    return true;
}

// F6- MinMaxArray using reference parameters
static void Function6()
{
    int[] arr = ReadArray("array");

    int min = 0, max = 0;
    MinMaxArray(arr, ref min, ref max);

    Console.WriteLine("Minimum value = " + min);
    Console.WriteLine("Maximum value = " + max);
}

static void MinMaxArray(int[] array, ref int min, ref int max)
{
    min = array[0];
    max = array[0];
    for (int i = 1; i < array.Length; i++)
    {
        if (array[i] < min) min = array[i];
        if (array[i] > max) max = array[i];
    }
}

// F7- Iterative factorial
static void Function7()
{
    int n = ReadInt("Enter a number (0 - 20): ");
    if (n < 0 || n > 20)
    {
        Console.WriteLine("Please enter a number between 0 and 20.");
        return;
    }
    Console.WriteLine($"{n}! = {Factorial(n)}");
}

static long Factorial(int number)
{
    long result = 1;
    for (int i = 2; i <= number; i++)
    {
        result *= i;
    }
    return result;
}

// F8- ChangeChar: replace the letter at a given position (0-based)
static void Function8()
{
    Console.Write("Enter a string: ");
    string text = Console.ReadLine()!;
    int position = ReadInt("Enter the position (0-based): ");
    Console.Write("Enter the new letter: ");
    char letter = Console.ReadLine()![0];

    if (position < 0 || position >= text.Length)
    {
        Console.WriteLine("Invalid position.");
        return;
    }

    Console.WriteLine("Result: " + ChangeChar(text, position, letter));
}

static string ChangeChar(string text, int position, char newChar)
{
    // Strings are immutable in C#, so we copy the characters, change one, and build a new string
    char[] chars = text.ToCharArray();
    chars[position] = newChar;
    return new string(chars);
}

// ===============================================================
// PART 2: ENUM AND STRUCT
// ===============================================================

// E1- Print all days of the week using the WeekDays enum
static void EnumStruct1()
{
    foreach (WeekDays day in Enum.GetValues(typeof(WeekDays)))
    {
        Console.WriteLine(day);
    }
}

// E2- Array of three Person structs
static void EnumStruct2()
{
    Person[] people = new Person[3];
    people[0] = new Person { Name = "Ahmed", Age = 25 };
    people[1] = new Person { Name = "Sara", Age = 22 };
    people[2] = new Person { Name = "Omar", Age = 30 };

    for (int i = 0; i < people.Length; i++)
    {
        Console.WriteLine($"Person {i + 1}: Name = {people[i].Name}, Age = {people[i].Age}");
    }
}

// E3- Season name -> month range
static void EnumStruct3()
{
    Console.Write("Enter a season name (Spring, Summer, Autumn, Winter): ");
    string input = Console.ReadLine()!.Trim();

    if (!Enum.TryParse(input, true, out Season season)
        || !Enum.IsDefined(typeof(Season), season)
        || char.IsDigit(input[0]))
    {
        Console.WriteLine("Invalid season name.");
        return;
    }

    switch (season)
    {
        case Season.Spring:
            Console.WriteLine("Spring: March to May");
            break;
        case Season.Summer:
            Console.WriteLine("Summer: June to August");
            break;
        case Season.Autumn:
            Console.WriteLine("Autumn: September to November");
            break;
        case Season.Winter:
            Console.WriteLine("Winter: December to February");
            break;
    }
}

// E4- Permissions enum: add, remove and check permissions
static void EnumStruct4()
{
    Permissions p = Permissions.Read | Permissions.Write;
    Console.WriteLine("Initial permissions:     " + p);

    p |= Permissions.Delete;     // add a permission
    Console.WriteLine("After adding Delete:     " + p);

    p &= ~Permissions.Write;     // remove a permission
    Console.WriteLine("After removing Write:    " + p);

    // check if a permission exists inside the variable
    Console.WriteLine("Has Read?    " + ((p & Permissions.Read) == Permissions.Read));
    Console.WriteLine("Has Write?   " + ((p & Permissions.Write) == Permissions.Write));
    Console.WriteLine("Has Delete?  " + p.HasFlag(Permissions.Delete));
    Console.WriteLine("Has Execute? " + p.HasFlag(Permissions.Execute));
}

// E5- Is the entered color a primary color?
static void EnumStruct5()
{
    Console.Write("Enter a color name: ");
    string input = Console.ReadLine()!.Trim();

    if (Enum.TryParse(input, true, out Colors color)
        && Enum.IsDefined(typeof(Colors), color)
        && !char.IsDigit(input[0]))
    {
        Console.WriteLine($"{color} is a primary color.");
    }
    else
    {
        Console.WriteLine($"{input} is not a primary color.");
    }
}

// E6- Distance between two points
static void EnumStruct6()
{
    Point p1 = new Point();
    p1.X = ReadDouble("Enter X of point 1: ");
    p1.Y = ReadDouble("Enter Y of point 1: ");

    Point p2 = new Point();
    p2.X = ReadDouble("Enter X of point 2: ");
    p2.Y = ReadDouble("Enter Y of point 2: ");

    double dx = p2.X - p1.X;
    double dy = p2.Y - p1.Y;
    double distance = Math.Sqrt(dx * dx + dy * dy);

    Console.WriteLine("Distance = " + distance);
}

// E7- Oldest of 3 persons
static void EnumStruct7()
{
    Person[] people = new Person[3];
    for (int i = 0; i < people.Length; i++)
    {
        Console.WriteLine($"Person {i + 1}:");
        Console.Write("Name: ");
        string name = Console.ReadLine()!;
        int age = ReadInt("Age: ");
        people[i] = new Person { Name = name, Age = age };
    }

    int oldest = 0;
    for (int i = 1; i < people.Length; i++)
    {
        if (people[i].Age > people[oldest].Age)
            oldest = i;
    }

    Console.WriteLine($"The oldest person is {people[oldest].Name}, Age = {people[oldest].Age}");
}

// ---------------------------------------------------------------
// Types (enums, structs, classes) - must come after the statements above
// ---------------------------------------------------------------

enum WeekDays
{
    Monday,
    Tuesday,
    Wednesday,
    Thursday,
    Friday,
    Saturday,
    Sunday
}

enum Season
{
    Spring,
    Summer,
    Autumn,
    Winter
}

[Flags]
enum Permissions
{
    None = 0,
    Read = 1,
    Write = 2,
    Delete = 4,
    Execute = 8
}

enum Colors
{
    Red,
    Green,
    Blue
}

struct Person
{
    public string Name { get; set; }
    public int Age { get; set; }
}

struct Point
{
    public double X { get; set; }
    public double Y { get; set; }
}

class Student
{
    public string Name = "";
}
