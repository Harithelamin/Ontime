using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Ontime.Server.DAL
{
    public class Users : IdentityUser
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public required string UserName { get; set; }
        public string? FullName { get; set; }
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? DateOfBirth { get; set; }
        //public string? ImgPath { get; set; }
        public string? Provider { get; set; }
        public string? Role { get; set; }
        public byte[]? Salt { get; set; }
        public string? Password { get; set;}
        [NotMapped]
        public bool isLoggedIn { get; set; }
    }


    public class Agents
    {
        public int Id { get; set; }
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public string? AgentCode { get; set; }
        public string? AgentName { get; set; }
        public virtual List<Accounts>? Accounts { get; set; }
        //public virtual Accounts? selectedAccount { get; set; }
    }
    public class AgentDetails
    {
        public int Id { get; set; }
        public string? AgentCode { get; set; }
        public string? AccountCode { get; set; }
        public string? CurrenceyCode { get; set; }
        public virtual DebitAndCredits? DebitAndCredits { get; set; }

    }
    public class Accounts
    {
        public int Id { get; set; }
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public string? AccountCode { get; set; }
        public string? AccountName { get; set; }
        public virtual Currencies? Currency { get; set; }
        public virtual List<DebitAndCredits>? DebitAndCredits { get; set; }
    }
    public class Currencies
    {
        public int Id { get; set; }
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public string? CurrenceyCode { get; set; }
        public string? CurrenceyName { get; set; }
    }
    public class Transactions
    {
        public int Id { get; set; }
        //[DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]        
        public DateTime? TransactionDate { get; set; }
        //public virtual User? IssuedBy { get; set; }
        public virtual Customers? Sender { get; set; }
        public virtual Customers? Beneficiary { get; set; }
        public virtual AgentDetails? DebitDetails { get; set; }
        public virtual AgentDetails? CreditDetails { get; set; }
        public virtual double? Rate { get; set; }
        public string? Status { get; set; }//Unpaid, Paid, Canceled
        //public virtual User? DeliveredBy { get; set; }
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime DeliveredDate { get; set; }
    }

    public class Customers
    {
        public int Id { get; set; }
        public string? MobileNo { get; set; }
        public string? WhatsNo { get; set; }
        public string? FullName { get; set; }
        public string? PaymentMethod { get; set; }
        public string? AccountName { get; set; }
        public string? AccountNumber { get; set; }

    }

    public class Rates
    {
        public int Id { get; set; }
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? DateOfRate { get; set; }
        public virtual Currencies? FromCurrencies { get; set; }
        public virtual Currencies? ToCurrencies { get; set; }
        public double? Rate { get; set; }
    }
    public class DebitAndCredits
    {
        public int Id { get; set; }
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime DebitAndCreditDate { get; set; }
        public string? DebitOrCredit { get; set; }
        public double? Amount { get; set; }
        public double? Commision { get; set; }
        public double? Total { get; set; }
    }
    public class SystemContekst : DbContext
    {
        public SystemContekst(DbContextOptions<SystemContekst> options)
                    : base(options)
            {
                Database.EnsureCreated();
            }

        public DbSet<Users> Users { get; set; }
        public DbSet<Currencies> Currencies { get; set; }
        public DbSet<Accounts> Accounts { get; set; }
        public DbSet<Rates> Rates { get; set; }
        public DbSet<Agents> Agents { get; set; }
        public DbSet<AgentDetails> AgentDetails { get; set; }
        public DbSet<DebitAndCredits> DebitAndCredits { get; set; }
        public DbSet<Customers> Customers { get; set; }
        public DbSet<Transactions> Transactions { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseLazyLoadingProxies();
        }

    }
}
