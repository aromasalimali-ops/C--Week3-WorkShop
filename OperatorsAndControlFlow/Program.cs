using System; // Gives us access to Console.

namespace OperatorsAndControlFlow
{
    class Program
    {
        // The program starts here.
        static void Main()
        {
            // ---- Task 1: Operators ----

            int points = 10; // int stores a whole number.
            points += 5;     // Add 5 to points. It becomes 15.
            points *= 2;     // Multiply points by 2. It becomes 30.

            // The $ lets us insert the value of points using {points}.
            Console.WriteLine($"Final points: {points}");

            // >= means greater than or equal to. A bool stores true or false.
            bool atLeast25 = points >= 25;
            Console.WriteLine($"At least 25 points: {atLeast25}");

            // Post-increment: save the current value (30), then increase points to 31.
            int afterPost = points++;
            Console.WriteLine($"points++ returned {afterPost}; points is now {points}");

            // Pre-increment: increase points to 32, then save that new value.
            int afterPre = ++points;
            Console.WriteLine($"++points returned {afterPre}; points is now {points}");

            // ---- Task 2: Grades and eligibility ----

            // Change these two values to test different results.
            int marks = 72;
            int attendance = 80;

            string grade; // string stores text, such as "A" or "Fail".

            // Check the cutoffs from highest to lowest. The first match sets the grade.
            if (marks >= 80)
            {
                grade = "A";
            }
            else if (marks >= 65)
            {
                grade = "B";
            }
            else if (marks >= 50)
            {
                grade = "C";
            }
            else
            {
                grade = "Fail"; // Marks are below 50.
            }

            // && means both conditions must be true.
            // Declare isEligible and set its value on the same line.
            bool isEligible = marks >= 50 && attendance >= 75;

            // Print the inputs and results to the terminal.
            Console.WriteLine($"Marks: {marks}, Attendance: {attendance}");
            Console.WriteLine($"Grade: {grade}");
            Console.WriteLine($"Pass eligible: {isEligible}");

            // Add Task 3 here, inside Main.
            // ---- Task 3 ----
int choice = 2;                  // TODO 1: test with 1, 3 and 9
Console.WriteLine("Library Menu");
Console.WriteLine("1. Borrow   2. Return   3. Renew");
Console.WriteLine($"Selected choice: {choice}");
switch (choice)
{
    case 1:
        Console.WriteLine("You selected Borrow.");
        break;
    case 2:
        Console.WriteLine("You selected Return.");
        break;
    case 3:
        Console.WriteLine("You selected Renew.");
        break;
    default:
        Console.WriteLine("Invalid choice.");
        break;
}

// TODO 2: switch on choice with cases 1, 2, 3 and a default

string? userName = null;         // TODO 3: ?? displays "Guest"
string displayName = userName ?? "Guest";
Console.WriteLine($"Display name: {displayName}");

userName ??= "Guest";
Console.WriteLine($"userName after ??=: {userName}");
// TODO 4: ??= assigns "Guest" only when userName is null
int[] dailyAttendance = { 20, 22, 21, 24, 23 }; // TODO 1: Monday to Friday
int total = 0;

// TODO 2: foreach — print each value and add it to total
Console.WriteLine("Daily attendance:");
foreach (int present in dailyAttendance)
{
    Console.WriteLine($"  {present}");
    total += present;
}
// TODO 3: for — print "Day 1: 20" through "Day 5: 23"
Console.WriteLine($"Total attendance: {total}");

for (int i = 0; i < dailyAttendance.Length; i++)
{
    Console.WriteLine($"Day {i + 1}: {dailyAttendance[i]}");
}
// TODO 4: while — count down from 3 to 1
int countdown = 3;
while (countdown >= 1)
{
    Console.WriteLine(countdown);
    countdown--;
}

bool runAgain = false;
do
{
// TODO 5: do-while — print "Attendance recorded" once with runAgain = false
 Console.WriteLine("Attendance recorded");
}
while (runAgain);

// ---- Task 5 ----
// TODO 1: nested for loops printing "Row 1 - Seat 1" to "Row 3 - Seat 4"
int seatCount = 0;

for (int row = 1; row <= 3; row++)
{
    for (int seat = 1; seat <= 4; seat++)
    {
        Console.WriteLine($"Row {row} - Seat {seat}");
        seatCount++;
    }
}
// TODO 1: count and print the total number of seats
Console.WriteLine($"Total seats: {seatCount}");

for (int i = 1; i <= 10; i++)
{
    if (i == 5)
    {
        continue;                // skip printing 5
    }
// TODO 2: for 1 to 10, continue at 5 and break at 8
Console.Write("Loop values: ");
 if (i == 8)
    {
        break;                   // leave the loop before printing 8
    }
    Console.Write($"{i} ");
}
Console.WriteLine();

// ---- Task 6 ----
// TODO 1: ask for two integers with Console.ReadLine()
Console.Write("Enter the first integer: ");
string firstInput = Console.ReadLine() ?? "";
Console.Write("Enter the second integer: ");
string secondInput = Console.ReadLine() ?? "";

// TODO 2: inside try, int.Parse both inputs and divide first by second
try
{
    int first = int.Parse(firstInput);
    int second = int.Parse(secondInput);
    int result = first / second;
    Console.WriteLine($"Result: {result}");
}
        
// TODO 3: catch FormatException and DivideByZeroException separately
catch (FormatException)
{
    Console.WriteLine("Error: please enter whole numbers only.");
}

// TODO 4: finally prints "Calculation complete"
catch (DivideByZeroException)
{
    Console.WriteLine("Error: cannot divide by zero.");
}
finally
{
    Console.WriteLine("Calculation complete");
}



        }
    }
}
