using System;

Console.WriteLine("======================================");
Console.WriteLine(" Student Exam Qualification Checker");
Console.WriteLine("======================================\n");

double test1, test2, assignment, project;

Console.Write("Enter Test 1 mark: ");
test1 = Convert.ToDouble(Console.ReadLine());

Console.Write("Enter Test 2 mark: ");
test2 = Convert.ToDouble(Console.ReadLine());

Console.Write("Enter Assignment 1 mark: ");
assignment = Convert.ToDouble(Console.ReadLine());

Console.Write("Enter Project mark: ");
project = Convert.ToDouble(Console.ReadLine());

double average =
    (test1 * 0.30) +
    (test2 * 0.50) +
    (assignment * 0.10) +
    (project * 0.10);

Console.WriteLine("\n==========================");
Console.WriteLine($"Weighted Average: {average:F2}%");

if (average >= 50)
{
    Console.WriteLine("Result: QUALIFIES for the exam.");
}
else
{
    Console.WriteLine("Result: DOES NOT qualify.");
}

Console.WriteLine("==========================");
