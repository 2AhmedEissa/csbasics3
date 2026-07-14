//Q1

double d = 9.99;
int x = (int)d;
Console.WriteLine(x);

// Output:
// 9

// Explanation:
// (int)d explicitly casts the double to int.
// The decimal part (.99) is removed, not rounded.


//Q2

int n = 5;
double d2 = n / 2.0;
Console.WriteLine(d2);

// Output:
// 2.5

// Explanation:
// Using 2.0 makes the division a double division instead of integer division.


//Q3

int age = int.Parse(Console.ReadLine());


//Q4

string s = "12a";
int x = int.Parse(s);
Console.WriteLine(x);

// Result:
// The program throws a FormatException.

// Explanation:
// "12a" is not a valid integer because it contains a letter.


//Q5

string s = "12a";

if (int.TryParse(s, out int x))
{
    Console.WriteLine(x);
}
else
{
    Console.WriteLine("Invalid");
}


//Q6

object o = 10;
int a = (int)o;
Console.WriteLine(a + 1);

// Output:
// 11

// Explanation:
// The object contains an int.
// It is cast back to int successfully, then 1 is added.


//Q7

object o = 10;
long x = (long)o;
Console.WriteLine(x);

// Result:
// The program throws an InvalidCastException.

// Explanation:
// The object actually stores an int, not a long.
// You cannot directly cast an object containing an int into a long.

// Correct way:

object o = 10;
long x = Convert.ToInt64(o);
Console.WriteLine(x);


//Q8

object o = 10;

long x;

if (o is int n)
{
    x = n;
}
else
{
    x = -1;
}

Console.WriteLine(x);

// Output:
// 10

// If conversion is not possible, it prints:
// -1


//Q9

string? name = null;
Console.WriteLine(name?.Length);

// Output:
// (blank)

// Explanation:
// ?. checks if name is null.
// Since it is null, it returns null instead of throwing an exception.


//Q10

string? name2 = null;
int length = name2?.Length ?? 0;
Console.WriteLine(length);

// Output:
// 0

// Explanation:
// name2?.Length returns null.
// ?? replaces the null with 0.


//Q11

string? s = null;
int x = int.Parse(s ?? "0");
Console.WriteLine(x);

// Problem:
// This only works when s is null.
// If s contains something like "abc", int.Parse still throws FormatException.

// Better solution:

if (int.TryParse(s, out int result))
{
    Console.WriteLine(result);
}
else
{
    Console.WriteLine(0);
}


//Q12

string? s = null;
Console.WriteLine(s!.Length);

// Result:
// The program throws a NullReferenceException.

// Explanation:
// ! only tells the compiler to ignore the null warning.
// It does NOT make the value non-null.

// Safe way:

Console.WriteLine(s?.Length ?? 0);


//Q13

string? s = null;
int x = Convert.ToInt32(s);
Console.WriteLine(x);

// Output:
// 0

// Explanation:
// Convert.ToInt32(null) returns 0 instead of throwing an exception.


//Q14

string? s = null;

// A
// int a = int.Parse(s);

// Result:
// Throws ArgumentNullException.

// B
int b = Convert.ToInt32(s);
Console.WriteLine(b);

// Output:
// 0

// Explanation:
// int.Parse(null) throws an exception.
// Convert.ToInt32(null) returns 0.


//Q15

string? user = null;

Console.WriteLine((user ?? "Guest").ToUpper());

// Output:
// GUEST

// If user = "Ahmed"
// Output:
// AHMED