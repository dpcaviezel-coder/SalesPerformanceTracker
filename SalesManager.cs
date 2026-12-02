namespace SalesPreformanceTracker
{
    public class SalesManager
    {
        private List<SalesRecord> sales = new();

        public void AddSale(SalesRecord sale)
        {
            sales.Add(sale);
        }

        public void RemoveSale(int id)
        {
            sales.RemoveAll(s => s.Id == id);
        }

        public SalesRecord? SearchSaleById(int id)
        {
            return sales.FirstOrDefault(s => s.Id == id);
        }

        public void DisplaySales()
        {             
            Console.WriteLine("==== Sales Records: ====");
            foreach (var sale in sales)
            {
                Console.WriteLine($"\nID: {sale.Id}");
                Console.WriteLine($" SalesPerson: {sale.SalesPerson.Name}"); 
                Console.WriteLine($"Amount: {sale.Amount}"); 
                Console.WriteLine($"Date: {sale.SaleDate.ToShortDateString()}"); 
                Console.WriteLine($"Region: {sale.Region}\n");
            }
            Console.WriteLine("=========================");
        }

        public void GetTotalSales()
        {
            var totalSales = sales.Sum(s => s.Amount);
            Console.WriteLine($"Total Sales in Store: {totalSales}");
        }

        public void GetSalesBySalesPerson(SalesPerson salesPerson)
        {
            var salesByPerson = sales
                .Where(s => s.SalesPerson == salesPerson)
                .ToList();

            if (salesByPerson.Any())
            {
                Console.WriteLine($"\nSales for {salesPerson.Name}:");

                foreach (var sale in salesByPerson)
                {
                    Console.WriteLine(
                        $"ID: {sale.Id}, " +
                        $"Amount: {sale.Amount}, " +
                        $"Date: {sale.SaleDate.ToShortDateString()}, " +
                        $"Region: {sale.Region}");
                }
            }
            else
            {
                Console.WriteLine(
                    $"No sales found for {salesPerson.Name}");
            }
        }

        public void GetAverageSalesByRegion(Region region)
        {
            var salesInRegion = sales
                .Where(s => s.Region == region)
                .ToList();

            if (salesInRegion.Any())
            {
                decimal average =
                    salesInRegion.Average(s => s.Amount);

                Console.WriteLine(
                    $"Average Sales in {region}: {average}");
            }
            else
            {
                Console.WriteLine(
                    $"No sales found in {region}.");
            }
        }

        public void GetHighestSaleByRegion(Region region)
        {
            var highestSale = sales.Where(s => s.Region == region).OrderByDescending(s => s.Amount).FirstOrDefault();
            if (highestSale != null)
            {
                Console.WriteLine($"Highest Sale in {region}: {highestSale.Amount} by {highestSale.SalesPerson.Name}");
            }
            else
            {
                Console.WriteLine($"No sales found in {region}.");
            }
        }

        public void GetSalesByRegion(Region region)
        {
            var salesInRegion = sales.Where(s => s.Region == region).ToList();
            if (salesInRegion.Any())
            {
                Console.WriteLine($"Sales in {region}:");
                foreach (var sale in salesInRegion)
                {
                    Console.WriteLine($"ID: {sale.Id}, SalesPerson: {sale.SalesPerson.Name}, Amount: {sale.Amount}, Date: {sale.SaleDate.ToShortDateString()}");
                }
            }
            else
            {
                Console.WriteLine($"No sales found in {region}.");
            }
        }

        public void DisplaySalesPeople()
        {
            var salesPeople = sales
                .Select(s => s.SalesPerson)
                .Distinct()
                .ToList();

            Console.WriteLine("Available SalesPeople:");

            for (int i = 0; i < salesPeople.Count; i++)
            {
                Console.WriteLine(
                    $"{i + 1}. {salesPeople[i].Name}");
            }
        }

        public SalesPerson? GetSalesPersonByIndex(int index)
        {
            var salesPeople = sales
                .Select(s => s.SalesPerson)
                .Distinct()
                .ToList();

            if (index < 1 || index > salesPeople.Count)
            {
                return null;
            }

            return salesPeople[index - 1];
        }

        public void SearchForPreviousSalesBySalesPerson(SalesPerson salesPerson)
        {
            var previousSales = sales.Where(s => s.SalesPerson == salesPerson).ToList();
            if (previousSales.Any())
            {
                Console.WriteLine($"Previous Sales by {salesPerson.Name}:");
                foreach (var sale in previousSales)
                {
                    Console.WriteLine($"ID: {sale.Id}, Amount: {sale.Amount}, Date: {sale.SaleDate.ToShortDateString()}, Region: {sale.Region}");
                }
            }
            else
            {
                Console.WriteLine($"No previous sales found for {salesPerson.Name}.");
            }
        }

        public void DisplaySaleIds()
        {
            Console.WriteLine("==== Available Sale IDs: ====");

            if (sales.Count == 0)
            {
                Console.WriteLine("No sales records found.");
            }
            else
            {
                foreach (SalesRecord sale in sales)
                {
                    Console.WriteLine($"ID: {sale.Id}");
                }
            }

            Console.WriteLine("=============================");
        }
    }
}
