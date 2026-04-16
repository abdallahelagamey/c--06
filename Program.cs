namespace c__06
{
    enum Grade { A, B, C, D, F }
    internal class Program
    {
        static void Main(string[] args)
        {
            #region question01
            //Console.Write("Enter first number: ");
            //double num1 = double.Parse(Console.ReadLine());

            //Console.Write("Enter second number: ");
            //double num2 = double.Parse(Console.ReadLine());

            //Console.Write("Enter operation (+, -, *, /): ");
            //char op = char.Parse(Console.ReadLine());

            //double result = op switch
            //{
            //    '+' => Calculator.Add(num1, num2),
            //    '-' => Calculator.Subtract(num1, num2),
            //    '*' => Calculator.Multiply(num1, num2),
            //    '/' => Calculator.Divide(num1, num2),
            //    _ => 0
            //};

            //Console.WriteLine($"Result: {result}");
            #endregion
            #region question02
            //    Console.Write("Enter circle radius: ");
            //    double r = double.Parse(Console.ReadLine());

            //    CircleCalc.CalculateCircle(r, out double a, out double c); 

            // Console.WriteLine($"Area: {a:F2}");
            //Console.WriteLine($"Circumference: {c:F2}");
            #endregion
            #region question03
    //        int[] scores = new int[5];


    //        for (int i = 0; i < 5; i++)
    //        {
    //            Console.Write($"Enter score for Student {i + 1}: ");
    //            scores[i] = int.Parse(Console.ReadLine());
    //        }

    //        Console.WriteLine("\n--- Report ---");


    //        for (int i = 0; i < 5; i++)
    //        {
    //            Grade studentGrade = GetGrade(scores[i]);
    //            Console.WriteLine($"Student {i + 1}: {scores[i]} -> Grade: {studentGrade}");
    //        }


    //        double avg = CalculateAverage(scores);
    //        GetMinMax(scores, out int min, out int max);

    //        Console.WriteLine($"\nAverage: {avg:F1}");
    //        Console.WriteLine($"Highest Score: {max}");
    //        Console.WriteLine($"Lowest Score: {min}");
    //    }


    //    static Grade GetGrade(int score)
    //    {
    //        if (score >= 90) return Grade.A;
    //        if (score >= 80) return Grade.B;
    //        if (score >= 70) return Grade.C;
    //        if (score >= 60) return Grade.D;
    //        return Grade.F;
    //    }


    //    static double CalculateAverage(int[] scores)
    //    {
    //        return scores.Average();
    //    }


    //    static void GetMinMax(int[] scores, out int min, out int max)
    //    {
    //        min = scores.Min();
    //        max = scores.Max();


    //    }
    //}
    #endregion
            #region class calculator for question01
    //class Calculator
    //{

    //    public static double Add(double a, double b) => a + b;
    //    public static double Subtract(double a, double b) => a - b;
    //    public static double Multiply(double a, double b) => a * b;

    //    public static double Divide(double a, double b)
    //    {
    //        if (b == 0)
    //        {
    //            Console.WriteLine("Error: Division by zero is not allowed.");
    //            return 0;
    //        }
    //        return a / b;
    //    }
    //}
    #endregion
            #region CircleCalc for question02
    //class CircleCalc
    //{
    //    public static void CalculateCircle(double radius, out double area, out double circumference)
    //    {
    //        area = Math.PI * Math.Pow(radius, 2);
    //        circumference = 2 * Math.PI * radius;
    //    }
    //}
    #endregion


}
