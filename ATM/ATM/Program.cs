using System.Globalization;
using System.Text;

namespace ATM;

class Program
{
    
    //Methods:
    // Check pin - ამოწმებს პინ კოდს 3 ცდით, და აბრუნებს TRUE/FALSE;
    // Show menu - აჩვენებს მენიუს;
    // Show Balance - აჩვენებს ბალანსს;
    // Read amount - კითხულობს თანხას, სანამ 0-ზე მეტი არ იქნება ინფუთი;
    // Deposit - ბალანსს უმატებს თანხას;
    // Withdraw - აკლებს თანხას, იმ შემთხვევაში თუ არის შესაძლებელი თანხის გატანა;
    // GetWithdraw error - თუ უარია წერს მიზენს, ან null-ს.
        
    const string CorrectPin = "1234";
    const int MaxAttempts = 3;
    const decimal StartBalance = 500m;
    const decimal WithdrawStep = 10m;
    
    
    static void Main(string[] args)
    {
        
        

        Console.OutputEncoding = Encoding.UTF8; // ქართული ასოები და ₾ სიმბოლო;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture; // 380.00 და არა 380,00

        if (!CheckPin())
        {
            Console.WriteLine("ბარათი დაბლოკილია.");
            return;
        }

        decimal balance = StartBalance;
        string? choice;

        do
        {
            ShowMenu();
            choice = Console.ReadLine()?.Trim();

            switch (choice)
            {
                case "1":
                    ShowBalance(balance);
                    break;
                case "2":
                    Deposit(ref balance);
                    break;
                case "3":
                    Withdraw(ref balance);
                    break;
                case "0":
                    Console.WriteLine("ნახვამდის!");
                    break;
                default:
                    Console.WriteLine("ასეთი მოქმედება არ არის.");
                    break;
            }
        }
        
        while (choice != "0");

    }

    static bool CheckPin()
    {
        for (int attemptsLeft = MaxAttempts; attemptsLeft > 0; attemptsLeft--)
        {
            Console.WriteLine("PIN კოდი: ");

            if (Console.ReadLine() == CorrectPin)
            {
                return true;
            }

            Console.WriteLine($"არასწორი PIN. დარჩა ცდა: {attemptsLeft - 1}");
        }
        return false;
    }

    static void ShowMenu()
    {
        Console.WriteLine();
        Console.WriteLine("1 - ბალანსი");
        Console.WriteLine("2 - თანხის შეტანა");
        Console.WriteLine("3 - თანხის გატანა");
        Console.WriteLine("0 - გასვლა");
        Console.Write("აირჩიე: ");
    }

    static void ShowBalance(decimal balance)
    {
        Console.WriteLine($"ბალანსი: {balance:F2} ₾");
    }

    static decimal ReadAmount(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            
            bool isNumber = decimal.TryParse(
                Console.ReadLine(),
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out decimal amount);

            if (isNumber && amount > 0)
            {
                return amount;
            }

            Console.WriteLine("შეიყვანე 0-ზე მეტი რიცხვი");
        }
    }

    static void Deposit(ref decimal balance)
    {
        balance += ReadAmount("რამდენი შეგაქვს: ");
        Console.WriteLine("თანხა შეტანილია.");
        ShowBalance(balance);
    }

    static void Withdraw(ref decimal balance)
    {
        decimal amount = ReadAmount("რამდენი გაგაქვს: ");
        string? error = GetWithdrawError(amount, balance);

        if (error != null)
        {
            Console.WriteLine(error);
            return;
        }
        
        balance -= amount;
        Console.WriteLine("თანხა გაცემულია.");
        ShowBalance(balance);
    }

    static string? GetWithdrawError(decimal amount, decimal balance)
    {
        if (amount % WithdrawStep != 0)
        {
            return $"თანხა {WithdrawStep}-ის ჯერადი უნდა იყოს.";
        }

        if (amount > balance)
        {
            return "ბალანსზე საკმარისი თანხა არ არის.";
        }

        return null;
    }
    
}