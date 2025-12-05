// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

// Console.ReadLine();
// Console.Read();
Console.Write("Enter readline => ");
Console.WriteLine(Console.ReadLine());
Console.Write("Enter read => ");
Console.WriteLine(Console.Read());
Console.Write("Read key: ");
Console.WriteLine(Console.ReadKey());

float points = 10.5F;
double morePoints = 2005.78;
dynamic person = 678;
var ufu = "jk";
var depth = 1.45f;
var longer = 145L;
Console.Write("{depth}");
Console.WriteLine(depth.GetType());

// constant
const double PI = 3.1415;
Console.Write("The 'PI' variable is => ");
Console.WriteLine(PI);

// const double ProfitRate;//error
const double ProfitRate = 12.4;

//const var speed = 10.5;//error

// To cast a variable:
int a = 10;
int b = 20;
float div = (float)a / b;

// ----------------------- Bitwise in C# -----------------------
int x = 3;

int xLeftShift = x << 2;
Console.Write("xLeftShift is => ");
Console.WriteLine(xLeftShift);

int xRightShift = x >> 1;
Console.Write("xRightShift is => ");
Console.WriteLine(xRightShift);

int y = 2;
int xAndY = x & y;
Console.Write("xAndY is => ");
Console.WriteLine(xAndY);

int xOrY = x | y;
Console.Write("xOrY is => ");
Console.WriteLine(xOrY);

int xXorY = x ^ y;
Console.Write("xXorY is => ");
Console.WriteLine(xXorY);

int notX = ~x;
Console.Write("notX is => ");
Console.WriteLine(notX);

byte byteNotX = (byte)~x;
Console.Write("byteNotX is => ");
Console.WriteLine(byteNotX);

Console.WriteLine("--------------------------------------------------------------------------------------");
Console.WriteLine("------------------------------- Assignment Operators in C# -------------------------------");
int number1 = 5;
int number2 = 8;

number1 += number2; //number1 = number1 + number2
number1 -= number2; //number1 = number1 - number2
number1 /= number2; //number1 = number1 / number2
number1 *= number2; //number1 = number1 * number2
number1 %= number2; //number1 = number1 % number2
// Bitwise
number1 &= number2; //number1 = number1 & number2
number1 |= number2; //number1 = number1 | number2
number1 ^= number2; //number1 = number1 ^ number2

Console.Write("number1 is => ");
Console.WriteLine(number1);
Console.Write("number2 is => ");
Console.WriteLine(number2);

// Type Conversion Methods
float floatNumber = 1203.34F;
int intNumber = Convert.ToInt32(floatNumber);

Console.WriteLine("--------------------------------------------------------------------------------------");
Console.WriteLine("------------------------------- Comparison Operators in C# -------------------------------");
var firstNumber = 10;
var secondNumber = 15;

//== != > >= < <= 
var equal = firstNumber == secondNumber;
Console.Write("equal is => ");
Console.WriteLine(equal);

var notEqual = firstNumber != secondNumber;
Console.Write("not equal is => ");
Console.WriteLine(notEqual);

var greater = firstNumber > secondNumber;
Console.Write("greater is => ");
Console.WriteLine(greater);

var less = firstNumber != secondNumber;
Console.Write("less is => ");
Console.WriteLine(less);

var greaterOrEqual = firstNumber >= secondNumber;
Console.Write("greaterOrEqual is => ");
Console.WriteLine(greaterOrEqual);

var lessOrEqual = firstNumber != secondNumber;
Console.Write("lessOrEqual is => ");
Console.WriteLine(lessOrEqual);

Console.WriteLine("--------------------------------------------------------------------------------------");
Console.WriteLine("------------------------------- Logical Operators in C# -------------------------------");
// && || !
var firstNumberIsBetween10And50 = firstNumber >= 10 && firstNumber < 50;
Console.Write("firstNumberIsBetween10And50 is => ");
Console.WriteLine(firstNumberIsBetween10And50);

var secondNumberIsLessThan10OrGreaterThan20 = secondNumber < 10 && secondNumber > 20;
Console.Write("secondNumberIsLessThan10OrGreaterThan20 is => ");
Console.WriteLine(secondNumberIsLessThan10OrGreaterThan20);

var notSecondNumberIsLessThan10OrGreaterThan20 = !secondNumberIsLessThan10OrGreaterThan20;
Console.Write("notSecondNumberIsLessThan10OrGreaterThan20 is => ");
Console.WriteLine(notSecondNumberIsLessThan10OrGreaterThan20);