using System.Globalization;
using System.Text;

namespace ParkingFeeCalculator;

class Program
{
    static void Main(string[] args)
    {
        // ₾ სიმბოლო რომ სწორად გამოჩნდეს კონსოლში
        Console.OutputEncoding = Encoding.UTF8;

        // რიცხვები ყოველთვის წერტილით დაიბეჭდოს (2.00, და არა 2,00)
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        
        // 1. ფიქსირებული მნიშვნელობები
        const decimal CarRate = 2.00m;
        const decimal MotorcycleRate = 1.00m;
        const decimal BusRate = 5.00m;
        const decimal TruckRate = 7.00m;
        
        const int FreeMinutes = 15; // უფასო წუთები
        const int NightThresholdMinutes = 720; // ღამის მომსახურების ზღვარი
        const decimal NightFee = 3.00m; // ღამის მომსახურების საფასური
        const decimal WeekendDiscount = 50m; // შაბათ-კვირის ფასდაკლება (%)
        const decimal RegularDiscount = 10m; // მუდმივი მომხმარებლის ფასდაკლება (%)
        const decimal ElectricDiscount = 15m; // ელექტროტრანსპორტის ფასდაკლება (%)
        const decimal MaxDiscount = 70m; // მაქსიმალური ფასდაკლება (%)
        const decimal MaxDailyPrice = 20.00m; // დღიური მაქსიმალური გადასახადი

        
        // 2. მონაცემების შეყვანა და ვალიდაცია
        // ტრანსპორტის ტიპი (ჯერ ვაჩვენებთ ტიპების სიას)
        Console.WriteLine("Vehicle Types:");
        Console.WriteLine($"  1 - Car        ({CarRate:F2} ₾ per hour)");
        Console.WriteLine($"  2 - Motorcycle ({MotorcycleRate:F2} ₾ per hour)");
        Console.WriteLine($"  3 - Bus        ({BusRate:F2} ₾ per hour)");
        Console.WriteLine($"  4 - Truck      ({TruckRate:F2} ₾ per hour)");
        Console.WriteLine();

        Console.Write("Vehicle Type (1-4): ");
        if (!int.TryParse(Console.ReadLine(), out int vehicleType))
        {
            Console.WriteLine("All inputs must be integers.");
            return;
        }

        if (vehicleType < 1 || vehicleType > 4)
        {
            Console.WriteLine("Vehicle type must be between 1 and 4.");
            return;
        }

        // კვირის დღე (ჯერ ვაჩვენებთ დღეების სიას)
        Console.WriteLine();
        Console.WriteLine("Weekdays:");
        Console.WriteLine("  1 - Monday");
        Console.WriteLine("  2 - Tuesday");
        Console.WriteLine("  3 - Wednesday");
        Console.WriteLine("  4 - Thursday");
        Console.WriteLine("  5 - Friday");
        Console.WriteLine("  6 - Saturday (Weekend)");
        Console.WriteLine("  7 - Sunday   (Weekend)");
        Console.WriteLine();

        Console.Write("Weekday (1-7): ");
        if (!int.TryParse(Console.ReadLine(), out int weekday))
        {
            Console.WriteLine("All inputs must be integers.");
            return;
        }

        if (weekday < 1 || weekday > 7)
        {
            Console.WriteLine("Weekday must be between 1 and 7.");
            return;
        }

        // პარკირების დრო წუთებში
        Console.WriteLine();
        Console.Write("Parking Duration (minutes): ");
        if (!int.TryParse(Console.ReadLine(), out int minutes))
        {
            Console.WriteLine("All inputs must be integers.");
            return;
        }

        if (minutes < 1 || minutes > 1440)
        {
            Console.WriteLine("Parking duration must be between 1 and 1440 minutes.");
            return;
        }

        // მუდმივი მომხმარებელი
        Console.Write("Regular Customer (1-Yes, 0-No): ");
        if (!int.TryParse(Console.ReadLine(), out int regularInput))
        {
            Console.WriteLine("All inputs must be integers.");
            return;
        }

        if (regularInput != 1 && regularInput != 0)
        {
            Console.WriteLine("Regular customer value must be 1 or 0.");
            return;
        }

        // ელექტროტრანსპორტი
        Console.Write("Electric Vehicle (1-Yes, 0-No): ");
        if (!int.TryParse(Console.ReadLine(), out int electricInput))
        {
            Console.WriteLine("All inputs must be integers.");
            return;
        }

        if (electricInput != 1 && electricInput != 0)
        {
            Console.WriteLine("Electric vehicle value must be 1 or 0.");
            return;
        }

        
        // 3. ტრანსპორტის სახელი და საათობრივი ტარიფი
        string vehicleName = vehicleType switch
        {
            1 => "Car",
            2 => "Motorcycle",
            3 => "Bus",
            4 => "Truck",
            _ => "Unknown"
        };

        decimal hourlyRate = vehicleType switch
        {
            1 => CarRate,
            2 => MotorcycleRate,
            3 => BusRate,
            4 => TruckRate,
            _ => 0m
        };

        
        // 4. დამხმარე ლოგიკური მნიშვნელობები
        bool isWeekend = weekday is 6 or 7;
        bool isRegular = regularInput == 1;
        bool isElectric = electricInput == 1;
        bool isBusOrTruck = vehicleType is 3 or 4;

        
        // 5. დაწყებული საათების გამოთვლა
        
        int chargedHours = 0;

        if (minutes > FreeMinutes)
        {
            chargedHours = minutes / 60;
            if (minutes % 60 != 0)
            {
                chargedHours++;
            }
        }
        // თუ minutes <= 15, chargedHours რჩება 0

        // 6. საბაზო ფასი
        decimal basePrice = chargedHours * hourlyRate;

        
        // 7. ღამის მომსახურების საფასური
        // ემატება ფასდაკლებამდე
        decimal nightFee;
        if (minutes > NightThresholdMinutes)
        {
            nightFee = NightFee;
        }
        else
        {
            nightFee = 0m;
        }

        decimal priceBeforeDiscount = basePrice + nightFee;

        
        // 8. ფასდაკლებები
        decimal totalDiscount = 0m;

        if (isWeekend)
        {
            totalDiscount += WeekendDiscount;
        }

        if (isRegular)
        {
            totalDiscount += RegularDiscount;
        }

        // ელექტრო ფასდაკლება: მხოლოდ თუ ელექტროა და არ არის Bus/Truck
        if (isElectric && !isBusOrTruck)
        {
            totalDiscount += ElectricDiscount;
        }

        // ფასდაკლების ზედა ზღვარი
        if (totalDiscount > MaxDiscount)
        {
            totalDiscount = MaxDiscount;
        }

        
        // 9. საბოლოო ფასი
        decimal finalPrice = priceBeforeDiscount * (100m - totalDiscount) / 100m;

        if (finalPrice > MaxDailyPrice)
        {
            finalPrice = MaxDailyPrice;
        }
        
        // 10. შედეგის დაბეჭდვა
        string dayType = isWeekend ? "Weekend" : "Weekday";

        Console.WriteLine();
        Console.WriteLine($"Vehicle: {vehicleName}");
        Console.WriteLine($"Day Type: {dayType}");
        Console.WriteLine($"Charged Hours: {chargedHours}");
        Console.WriteLine();
        Console.WriteLine($"Base Price: {basePrice:F2} ₾");
        Console.WriteLine($"Night Service Fee: {nightFee:F2} ₾");
        Console.WriteLine($"Total Discount: {totalDiscount}%");
        Console.WriteLine();
        Console.WriteLine($"Final Price: {finalPrice:F2} ₾");
    }
}