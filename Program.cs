namespace C__basic_oppgave_uke_3;

public class Calculator
{
    public double Addisjon(double a, double b)
    {
        return a + b;
    }

    public double Addisjon(List<double> numbers)
    {
        return numbers.Sum();
    }
    public double Subtraksjon(double a, double b)
    {
        return a - b;
    }
    public double Subtraksjon(List<double> numbers)
    {
        double result = numbers[0];

        for (int i = 1; i < numbers.Count; i++)
        {
            result -= numbers[i];
        }
        return result;
    }
    public double Multiplikasjon(double a, double b)
    {
        return a * b;
    }

    public double Multiplikasjon(List<double> numbers)
    {
        double result = 1;

        foreach (double number in numbers)
        {
            result *= number;
        }
        return result;
    }

    public double Divisjon(double a, double b)
    {
        if (b == 0)
        {
            throw new DivideByZeroException("Kan ikke dele på 0 din ånnas");
        }

        return a / b;
    }

    public double Divisjon(List<double> numbers)
    {
        double result = numbers[0];

        for (int i = 1; i < numbers.Count; i++)
        {
            if (numbers[i] == 0)
            {
                throw new DivideByZeroException("Kan ikke dele på 0 din ånnas");
            }
            result /= numbers[i];
        }

        return result;
    }
}








public class CalculatorQuestions
{
    static void Main(string[] args)
    {
        Calculator calculator = new Calculator();
        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine("Velkommen til kurwa-kalkulatoren!");
            Console.WriteLine("Velg en operasjon:");
            Console.WriteLine("1. Addisjon");
            Console.WriteLine("2. Subtraksjon");
            Console.WriteLine("3. Multiplikasjon");
            Console.WriteLine("4. Divisjon");
            Console.WriteLine("5. Avslutt");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.WriteLine("Tast inn tallene du ønsker å legge sammen, med mellomrom mellom hvert tall som skal legges sammen");
                    break;
                case "2":
                    Console.WriteLine("Tast inn tallene du ønsker å subtrahere fra hverandre, med mellomrom mellon hvert tall som skal trekkes fra");
                    break;
                case "3":
                    Console.WriteLine("Tast inn tallene du ønsker å multiplisere, med mellomrom mellom hvert tall du ønsker å gange");
                    break;
                case "4":
                    Console.WriteLine("Tast inn tallene du ønsker å gjøre divisjon med, med mellomrom mellom hvert tall du ønsker å dele på");
                    break;
                case "5":
                    Console.WriteLine("Avslutter...");
                    isRunning = false;
                    continue;
                default:
                    Console.WriteLine("Ugyldig valg, prøv igjen.");
                    continue;
            }
            string? input = Console.ReadLine();

            List<double>? numbers = ParseNumbers(input);

            if (numbers == null || numbers.Count < 2)
            {
                Console.WriteLine("Du må skrive inn minst to gyldige tall.");
                continue;
            }

            try
            {
                double result = RunCalculation(calculator, choice, numbers);
                Console.WriteLine($"Resultat: {result}");
            }
            catch (DivideByZeroException exception)
            {
                Console.WriteLine($"Feil: {exception.Message}");
            }
            catch (InvalidCastException exception)
            {
                Console.WriteLine($"Feil: {exception.Message}");
            }

        }

        Console.WriteLine("Programmet er avsluttet.");
    }

    public static List<double>? ParseNumbers(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return null;
        }

        string[] parts = input.Split(" ", StringSplitOptions.RemoveEmptyEntries);
        List<double> numbers = new List<double>();

        foreach (string part in parts)
        {
            bool success = double.TryParse(part, out double number);

            if (!success)
            {
                return null;
            }

            numbers.Add(number);
        }

        return numbers;
    }


    public static double RunCalculation(Calculator calculator, string? choice, List<double> numbers)
    {
        bool hasExactlyTwoNumbers = numbers.Count == 2;

        switch (choice)
        {
            case "1":
                if (hasExactlyTwoNumbers)
                {
                    return calculator.Addisjon(numbers[0], numbers[1]);
                }
                return calculator.Addisjon(numbers);

            case "2":
                if (hasExactlyTwoNumbers)
                {
                    return calculator.Subtraksjon(numbers[0], numbers[1]);
                }
                return calculator.Subtraksjon(numbers);

            case "3":
                if (hasExactlyTwoNumbers)
                {
                    return calculator.Multiplikasjon(numbers[0], numbers[1]);
                }
                return calculator.Multiplikasjon(numbers);

            case "4":
                if (hasExactlyTwoNumbers)
                {
                    return calculator.Divisjon(numbers[0], numbers[1]);
                }
                return calculator.Divisjon(numbers);

            default:
                throw new InvalidOperationException("Ugyldig menyvalg.");
        }
    }




}

