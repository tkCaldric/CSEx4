using Training.Codes.ItemA;
using Training.Codes.ItemB;
using Training.Codes.ItemC;
using Training.Codes.ItemD;

namespace Training.Codes;


public class Program
{
    static void Main()
    {
        SavingsAccount saver1 = new SavingsAccount(2000.00);
        SavingsAccount saver2 = new SavingsAccount(3000.00);

        SavingsAccount.ModifyInterestRate(0.04);

        saver1.CalculateMonthlyInterest();
        saver2.CalculateMonthlyInterest();

        
        Console.WriteLine(saver1.GetBalance());
        Console.WriteLine(saver2.GetBalance());

        SavingsAccount.ModifyInterestRate(0.05);

        saver1.CalculateMonthlyInterest();
        saver2.CalculateMonthlyInterest();

        Console.WriteLine(saver1.GetBalance());
        Console.WriteLine(saver2.GetBalance());

        Score[] scores = new Score[]
        {
            new Score("Smith", "John", 70),
            new Score("Doe", "Mary", 85),
            new Score("Page", "Alice", 82),
            new Score("Cooper", "Jill", 97),
            new Score("Flintstone", "Fred", 66),
            new Score("Rubble", "Barney", 80),
            new Score("Smith", "Judy", 48),
            new Score("Dean", "James", 90),
            new Score("Russ", "Joe", 55),
            new Score("Wolfe", "Bill", 73),
            new Score("Dart", "Mary", 54),
            new Score("Rogers", "Chris", 78),
            new Score("Toole", "Pat", 51),
            new Score("Khan", "Omar", 93),
            new Score("Smith", "Ann", 95)
        };
        Console.WriteLine(ScoreInfos.GetNumScores(scores));

        Console.WriteLine(ScoreInfos.GetAverage(scores));

        Console.WriteLine(ScoreInfos.GetNumberAListers(scores));

        ScoreInfos.PrintPassingStudents(scores);

        Circle c1 = new Circle(5,6,10.5);
        Point p1 = new Point(2,3);

        Console.WriteLine(c1.GetArea());
        Console.WriteLine(c1.GetCircumference());
        Console.WriteLine(c1.GetVolume());
        Console.WriteLine(c1.ToString());

        Console.WriteLine(p1.ComputeDistance());
        Console.WriteLine(p1.ToString());

        Dimension d1 = new Dimension(10, 20, 30);
        Dimension d2 = new Dimension(10, 20, 30);

        Console.WriteLine(d1);
        Console.WriteLine(d2);

        int totalArea = d1 + d2;
        Console.WriteLine(totalArea);

    }
}