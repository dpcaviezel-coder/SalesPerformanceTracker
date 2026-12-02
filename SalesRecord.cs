namespace SalesPreformanceTracker
{
    public class SalesRecord
    {
        public int Id { get; set; }
        public SalesPerson SalesPerson { get; private set; }
        public decimal Amount { get; set; }
        public DateTime SaleDate { get; set; }
        public Region Region { get; set; }

        public SalesRecord(
            int id,
            SalesPerson salesPerson,
            decimal amount,
            DateTime saleDate,
            Region region)
        {
            Id = id;
            SalesPerson = salesPerson;
            Amount = amount;
            SaleDate = saleDate;
            Region = region;
        }
    }
}