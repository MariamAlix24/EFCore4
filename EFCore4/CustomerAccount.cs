using EFCore4.Enums;
namespace EFCore4
{
    public class CustomerAccount
    {
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }
        public string AccountNumber { get; set; }
        public Account Account { get; set; }
        public OwnershipType OwnershipType { get; set; }
        public DateTime OwnershipStartDate { get; set; }
        public AccountStatus AccountStatus { get; set; }
    }
}
