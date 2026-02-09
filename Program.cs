//QUESTION 1

// 9
// Explanation:
// Casting double to int truncates the decimal part. It does not round.
// So 9.99 → 9.

//================================================

//QUESTION 2
int n = 5;
double d2 = n / 2.0;
Console.WriteLine(d2);
//================================================

//QUESTION 3
int age = int.Parse(Console.ReadLine()!);
//================================================

//QUESTION 4

//"12a" is not a valid integer → FormatException.

//================================================

//QUESTION 5

string s = "12a";

if (int.TryParse(s, out int x))
    Console.WriteLine(x);
else
    Console.WriteLine("Invalid");
//================================================

//QUESTION 6

//output :11

// Explanation:

// 10 is boxed into object

// Cast back to int (valid)

// 10 + 1 = 11

//================================================

//QUESTION 7

// The object contains an int, not a long.
// we cannot directly unbox to a different value type.

object o = 10;
long v = (long)(int)o;
Console.WriteLine(v);
//================================================



//QUESTION 8

// Problem:
// This doesn’t compile.

// Safe fix (print -1 if not possible):

long y = o is long l ? l : -1;   //  don't sure
Console.WriteLine(y); 
//================================================


//QUESTION 9
string? name = null;
Console.WriteLine(name?.Length);
// output : blank line (null)
//=================================================


//QUESTION 10

// length = 0

// Explanation:

// name2?.Length → null

// ?? 0 provides fallback value
//=================================================

//QUESTION 11

// What’s wrong:
// This looks safe but hides bugs.
// we can silently convert invalid/missing input to 0.

// solution:

// int.TryParse(s, out int x);

//=================================================


//QUESTION 12

// NullReferenceException

// explanation:
// ! only silences the compiler — it does not prevent runtime nulls.

// Safe handling:

Console.WriteLine(s?.Length ?? 0);

//=================================================

//QUESTION 13

//  output: 0
// Explanation:
// Convert.ToInt32(null) returns 0

//=================================================

//QUESTION 14


// int.Parse(s)	=> Exception
// Convert.ToInt32(s) =>	0

// explanation:

// Parse expects valid string

// Convert handles null gracefully

//=================================================



//QUESTION 15

Console.WriteLine(user?.ToUpper() ?? "Guest");
//==================================================





