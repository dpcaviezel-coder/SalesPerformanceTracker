using System;

namespace SalesPreformanceTracker
{
    class Program
    {
        static void Main(string[] args)
        {
            SalesManager manager = new();

            // Sample Data
            manager.AddSale(
                new SalesRecord(
                    1,
                    new SalesPerson(
                        "Reinan Tatsuki",
                        1234,
                        5,
                        "(555) 123-4567"),
                    1000.00m,
                    DateTime.Now,
                    Region.East));

            manager.AddSale(
                new SalesRecord(
                    2,
                    new SalesPerson(
                        "Lunamaria Smith",
                        5678,
                        3,
                        "(555) 987-6543"),
                    1500.00m,
                    DateTime.Now,
                    Region.East));

            manager.AddSale(
                new SalesRecord(
                    3,
                    new SalesPerson(
                        "Haisley Hanson",
                        9012,
                        2,
                        "(555) 456-7890"),
                    2000.00m,
                    DateTime.Now,
                    Region.East));

            bool running = true;

            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("Welcome to the Sales Performance Tracker!");
                Console.WriteLine("=========================================");
                Console.WriteLine("1. Add Sale");
                Console.WriteLine("2. Remove Sale");
                Console.WriteLine("3. Search Sale by ID");
                Console.WriteLine("4. Display Sales");
                Console.WriteLine("5. Get Total Sales");
                Console.WriteLine("6. Get Average Sales by Region");
                Console.WriteLine("7. Get Highest Sale by Region");
                Console.WriteLine("8. Get Sales by Region");
                Console.WriteLine("9. Get Sales by SalesPerson");
                Console.WriteLine("10. Exit");
                Console.WriteLine("=========================================");

                Console.Write("Enter your choice: ");

                if (!int.TryParse(
                    Console.ReadLine(),
                    out int choice))
                {
                    Console.WriteLine("Invalid menu option.");
                    continue;
                }

                switch (choice)
                {
                    case 1:

                        Console.Write("Enter Sale ID: ");

                        if (!int.TryParse(
                            Console.ReadLine(),
                            out int saleId))
                        {
                            Console.WriteLine("Invalid Sale ID.");
                            break;
                        }

                        Console.Write("Enter SalesPerson Name: ");
                        string salesPersonName =
                            Console.ReadLine() ?? "";

                        Console.Write(
                            "Enter SalesPerson Pin Number: ");

                        if (!int.TryParse(
                            Console.ReadLine(),
                            out int pinNumber))
                        {
                            Console.WriteLine(
                                "Invalid Pin Number.");
                            break;
                        }

                        Console.Write(
                            "Enter SalesPerson Years Worked: ");

                        if (!int.TryParse(
                            Console.ReadLine(),
                            out int yearsWorked))
                        {
                            Console.WriteLine(
                                "Invalid Years Worked.");
                            break;
                        }

                        Console.Write(
                            "Enter SalesPerson Phone Number: ");

                        string phoneNumber =
                            Console.ReadLine() ?? "";

                        Console.Write(
                            "Enter Sale Amount: ");

                        if (!decimal.TryParse(
                            Console.ReadLine(),
                            out decimal saleAmount))
                        {
                            Console.WriteLine(
                                "Invalid Sale Amount.");
                            break;
                        }

                        Console.Write(
                            "Enter Sale Date (yyyy-MM-dd): ");

                        if (!DateTime.TryParse(
                            Console.ReadLine(),
                            out DateTime saleDate))
                        {
                            Console.WriteLine(
                                "Invalid Sale Date.");
                            break;
                        }

                        Region? saleRegion =
                            GetRegionFromUser();

                        if (saleRegion == null)
                        {
                            break;
                        }

                        SalesPerson newSalesPerson =
                            new SalesPerson(
                                salesPersonName,
                                pinNumber,
                                yearsWorked,
                                phoneNumber);

                        SalesRecord newSale =
                            new SalesRecord(
                                saleId,
                                newSalesPerson,
                                saleAmount,
                                saleDate,
                                saleRegion.Value);

                        manager.AddSale(newSale);

                        Console.WriteLine(
                            "Sale added successfully.");

                        break;

                    case 2:

                        manager.DisplaySaleIds();

                        Console.Write(
                            "Enter Sale ID to remove: ");

                        if (!int.TryParse(
                            Console.ReadLine(),
                            out int removeSaleId))
                        {
                            Console.WriteLine(
                                "Invalid Sale ID.");
                            break;
                        }

                        SalesRecord? saleToRemove =
                            manager.SearchSaleById(
                                removeSaleId);

                        if (saleToRemove == null)
                        {
                            Console.WriteLine(
                                $"No sale found with ID {removeSaleId}.");
                            break;
                        }

                        manager.RemoveSale(removeSaleId);

                        Console.WriteLine(
                            $"Sale {removeSaleId} was removed.");

                        break;

                    case 3:

                        Console.Write(
                            "Enter Sale ID to search: ");

                        if (!int.TryParse(
                            Console.ReadLine(),
                            out int searchSaleId))
                        {
                            Console.WriteLine(
                                "Invalid Sale ID.");
                            break;
                        }

                        SalesRecord? sale =
                            manager.SearchSaleById(
                                searchSaleId);

                        if (sale == null)
                        {
                            Console.WriteLine(
                                $"No sale found with ID {searchSaleId}.");
                            break;
                        }

                        Console.WriteLine(
                            $"Sale ID: {sale.Id}");

                        Console.WriteLine(
                            $"SalesPerson: {sale.SalesPerson.Name}");

                        Console.WriteLine(
                            $"Amount: {sale.Amount}");

                        Console.WriteLine(
                            $"Date: {sale.SaleDate.ToShortDateString()}");

                        break;

                    case 4:

                        manager.DisplaySales();

                        break;

                    case 5:

                        manager.GetTotalSales();

                        break;

                    case 6:

                        Region? averageRegion =
                            GetRegionFromUser();

                        if (averageRegion != null)
                        {
                            manager.GetAverageSalesByRegion(
                                averageRegion.Value);
                        }

                        break;

                    case 7:

                        Region? highestRegion =
                            GetRegionFromUser();

                        if (highestRegion != null)
                        {
                            manager.GetHighestSaleByRegion(
                                highestRegion.Value);
                        }

                        break;

                    case 8:

                        Region? salesRegion =
                            GetRegionFromUser();

                        if (salesRegion != null)
                        {
                            manager.GetSalesByRegion(
                                salesRegion.Value);
                        }

                        break;

                    case 9:

                        manager.DisplaySalesPeople();

                        Console.Write(
                            "Select a SalesPerson: ");

                        if (!int.TryParse(
                            Console.ReadLine(),
                            out int salespersonChoice))
                        {
                            Console.WriteLine(
                                "Invalid selection.");

                            break;
                        }

                        SalesPerson? salesPerson = manager.GetSalesPersonByIndex(
                                salespersonChoice);
                        SalesPerson? selectedPerson =
                            salesPerson;

                        if (selectedPerson == null)
                        {
                            Console.WriteLine(
                                "SalesPerson not found.");

                            break;
                        }

                        manager.GetSalesBySalesPerson(
                            selectedPerson!);

                        break;

                    case 10:

                        running = false;

                        Console.WriteLine(
                            "Goodbye!");

                        break;

                    default:

                        Console.WriteLine(
                            "Invalid choice.");

                        break;
                }
            }
        }

        static Region? GetRegionFromUser()
        {
            Console.WriteLine();
            Console.WriteLine("Select a Region:");

            foreach (Region regionValue in
                     Enum.GetValues(typeof(Region)))
            {
                Console.WriteLine(
                    $"{(int)regionValue}. {regionValue}");
            }

            string input =
                Console.ReadLine() ?? "";

            if (int.TryParse(input, out int regionNumber)
                && Enum.IsDefined(
                    typeof(Region),
                    regionNumber))
            {
                return (Region)regionNumber;
            }

            Console.WriteLine(
                "Invalid region selected.");

            return null;
        }
    }
}
