namespace SalesPreformanceTracker
{
    public class SalesPerson
    {
        public string Name { get; set; }
        public int PinNumber { get; set; }
        public int YearsWorked { get; set; }
        public string PhoneNumber { get; set; }

        public SalesPerson(
            string name,
            int pinNumber,
            int yearsWorked,
            string phoneNumber)
        {
            Name = name;
            PinNumber = pinNumber;
            YearsWorked = yearsWorked;
            PhoneNumber = phoneNumber;
        }
    }
}