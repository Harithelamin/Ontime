namespace Ontime.Server.DAL
{
    public static class DBInit
    {
        public static void Initialize(IApplicationBuilder app)
        {
            var serviceScope = app.ApplicationServices.CreateScope();
            var db = serviceScope.ServiceProvider.GetService<SystemContekst>();
            db.Database.EnsureDeleted();
            db.Database.EnsureCreated();


            var salt = ComputeHash.LagSalt();

            // lag en påoggingsbruker
            var userAdmin = new Users
            {
                FullName = "Harith Elamin",
                UserName = "harithelamin",
                PhoneNumber = "+249999854242",
                Email = "tset@yahoo.com",
                DateOfBirth = new DateTime(1985, 02, 04),                
                //ImgPath = "null",
                Provider = "Google",
                Salt= salt,
                PasswordHash = ComputeHash.HashString("123", salt),
                Role = "Admin",
                
            };
            var user = new Users
            {
                FullName = "Hassan Ali",
                UserName = "hassan",
                PhoneNumber = "+89542222",
                Email = "user@shoot.com",
                DateOfBirth = new DateTime(2000, 12, 10),
                Salt = salt,
                PasswordHash = ComputeHash.HashString("123", salt),
                //PictureUrl = "null",
                Provider = "Google",
                Role = "User"
            };
            //byte[] salt = UserRepository.LagSalt();
            //userAdmin.Salt = UserRepository.LagSalt();
            //string hash111 = UserRepository.HashString("1234", userAdmin.Salt);
            //userAdmin.PasswordHash = UserRepository.HashString("1234", userAdmin.Salt);
            db.Users.Add(userAdmin);
            db.Users.Add(user);
            foreach (var s in db.Users)
            {
                Console.WriteLine(s.UserName);
                Console.WriteLine(s.PasswordHash);
                Console.WriteLine("//");
            }



            //
            //currencies
            var AED = new Currencies
            {
                CurrenceyCode = "AED",
                CurrenceyName = "Dirhim"
            };
            db.Currencies.Add(AED);
            db.SaveChanges();
            //
            var SDP = new Currencies
            {
                CurrenceyCode = "SDP",
                CurrenceyName= "Pound"               
            };
            db.Currencies.Add(SDP);
            db.SaveChanges();
            //
            var USD = new Currencies
            {
                CurrenceyCode = "USD",
                CurrenceyName = "US Dolar"
            };
            db.Currencies.Add(USD);
            db.SaveChanges();

            //
            //Account
            var Account1 = new Accounts()
            {
                AccountCode = "Acc1",
                AccountName = "Acc1",
                Currency = AED,


            };
            db.Accounts.Add(Account1);
            db.SaveChanges();

            //Account
            var Account2 = new Accounts()
            {
                AccountCode = "Acc2",
                AccountName = "Acc2",
                Currency = AED,
            };
            db.Accounts.Add(Account2);
            db.SaveChanges();

            //Account
            var Account3 = new Accounts()
            {
                AccountCode = "Acc3",
                AccountName = "Acc3",
                Currency = AED,
                DebitAndCredits = new List<DebitAndCredits> { new DebitAndCredits() }
            };
            Account3.DebitAndCredits.Add(new DebitAndCredits() { DebitOrCredit = "Debit", Amount = 10000 });
            Account3.DebitAndCredits.Add(new DebitAndCredits() { DebitOrCredit = "Credit", Amount = 125444 });
            Account3.DebitAndCredits.Add(new DebitAndCredits() { DebitOrCredit = "Credit", Amount = 80000 });

            db.Accounts.Add(Account3);
            db.SaveChanges();

            //Account
            var Account4 = new Accounts()
            {
                AccountCode = "Acc4",
                AccountName = "Acc4",
                Currency = SDP,
            };
            db.Accounts.Add(Account4);
            db.SaveChanges();
            //Agent
            var MFaisal = new Agents();
            //MFaisal.selectedAccount = null;
            MFaisal.AgentCode = "MFaisal";
            MFaisal.AgentName = "MFaisal";
            MFaisal.Accounts = new List<Accounts> { Account1, Account2, Account3, Account4 };
            db.Agents.Add(MFaisal);
            db.SaveChanges();

            //Rate
            var AEDRate = new Rates();
            AEDRate.FromCurrencies = AED;
            AEDRate.ToCurrencies = SDP;
            AEDRate.Rate = 240;
            db.Rates.Add(AEDRate);
            db.SaveChanges();
            //
            var SDPRate = new Rates();
            SDPRate.FromCurrencies = SDP;
            SDPRate.ToCurrencies = AED;
            SDPRate.Rate = 250;
            db.Rates.Add(SDPRate);
            db.SaveChanges();
            //
            var AEDAED = new Rates();
            AEDAED.FromCurrencies = AED;
            AEDAED.ToCurrencies = AED;
            AEDAED.Rate = 1;
            db.Rates.Add(AEDAED);
            db.SaveChanges();
            //db.SaveChanges();
            //
            var SDPSDP = new Rates();
            SDPSDP.FromCurrencies = SDP;
            SDPSDP.ToCurrencies = SDP;
            SDPSDP.Rate = 1;
            db.Rates.Add(SDPSDP);
            db.SaveChanges();
            //
            foreach (var s in db.Currencies)
            {
                Console.WriteLine(s.CurrenceyCode);
                Console.WriteLine(s.CurrenceyName);
                Console.WriteLine("//");
            }
            //
            foreach (var s in db.Accounts)
            {
                Console.WriteLine(s.AccountCode);
                //Console.WriteLine(s.AccountName);
                Console.WriteLine(s.Currency.CurrenceyName);
                if (s.DebitAndCredits != null)
                {
                    foreach (var t in s.DebitAndCredits)
                    {
                        Console.WriteLine(t.Id);
                        Console.WriteLine(t.Amount);
                        Console.WriteLine(t.DebitOrCredit);

                    }
                }
                else { Console.WriteLine("No Debit or Credit"); }


                Console.WriteLine("//");

            }




            //
            db.SaveChanges();

            
        }
    }
}
