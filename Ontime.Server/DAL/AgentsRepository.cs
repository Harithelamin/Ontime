using Microsoft.EntityFrameworkCore;

namespace Ontime.Server.DAL
{
    public class AgentsRepository : IAgentsRepository
    {
        private SystemContekst _db;
        private readonly ILogger<AgentsRepository> _log;

        public AgentsRepository(SystemContekst db, ILogger<AgentsRepository> log)
        {
            _db = db;
            _log = log;
        }
        public async Task<bool> CreateAgent(Agents agents)
        {
            if (agents == null) throw new ArgumentNullException(nameof(agents));
            else
            {
                try
                {
                    var AgentExsisting = await _db.Agents.FindAsync(agents.AgentCode);
                    if (AgentExsisting == null)
                    {
                        var NewAgent = new Agents();
                        NewAgent.AgentCode = agents.AgentCode;
                        NewAgent.AgentName = agents.AgentName;
                        _db.Agents.Add(NewAgent);
                        await _db.SaveChangesAsync();
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                }
                catch (Exception e)
                {
                    _log.LogInformation(e.Message);
                    return false;
                }
            }
        }

        public async Task<List<Agents>> GetAgents()
        {
            try
            {
                List<Agents> agents = await _db.Agents.Select(k => new Agents
                {
                    AgentCode = k.AgentCode,
                    AgentName = k.AgentName,
                    Accounts= k.Accounts,
                    
                }).ToListAsync();
                return agents;
            }
            catch (Exception e)
            {
                _log.LogInformation(e.Message);
                return null;
            }
        }

        public Task<bool> DeleteAgents(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<Agents> GetAnAgent(string id)
        {

            try
            {
                Agents foundAgent = await _db.Agents.FindAsync(id);
                return foundAgent;
            }
            catch (Exception e)
            {
                _log.LogInformation(e.Message);
                return null;
            }
        }

        public Task<bool> UpdateAgent(Agents Agents)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> CreateAccount(string agent, string curencey, Accounts accounts)
        {
            if (agent == null || curencey==null || accounts== null) throw new ArgumentNullException(nameof(agent));
            else
            {
                try
                {
                    var AgentExsisting = await _db.Agents.FindAsync(agent);
                    if (AgentExsisting == null)
                    {
                        return false;

                    }
                    var CurenceyExsisting = await _db.Currencies.FindAsync(curencey);
                    if (CurenceyExsisting == null)
                    {
                        return false;

                    }
                    else
                    {
                        accounts.Currency =  CurenceyExsisting;
                        AgentExsisting.Accounts.Add(accounts);
                        _db.Agents.Update(AgentExsisting);
                        await _db.SaveChangesAsync();
                        return true;
                    }

                }
                catch (Exception e)
                {
                    _log.LogInformation(e.Message);
                    return false;
                }
            }
        }

        public async Task<List<Accounts>> GetAgentAccounts(string agent)
        {
            try
            {
                Agents foundAgent = await _db.Agents.FindAsync(agent);
                if (foundAgent != null)
                {
                    List<Accounts> accounts = new List<Accounts>();
                    foreach (var item in foundAgent.Accounts) 
                    { 
                        accounts.Add(item);
                    
                    }
                    return accounts;                   
                }
                else
                    return null;
            }
            catch (Exception e)
            {
                _log.LogInformation(e.Message);
                return null;
            }
        }
        public async Task<Accounts> GetAnAccount(string id)
        {

            try
            {
                Accounts foundAccount = await _db.Accounts.FindAsync(id);
                return foundAccount;
            }
            catch (Exception e)
            {
                _log.LogInformation(e.Message);
                return null;
            }
        }
        public async Task<Currencies> GetAccountCurrencies(string account)
        {
            try
            {
                Accounts foundAccount = await _db.Accounts.FindAsync(account);

                if (foundAccount != null) { return foundAccount.Currency; }
                else
                    return null;
            }
            catch (Exception e)
            {
                _log.LogInformation(e.Message);
                return null;
            }
        }

        public Task<bool> Credit(string agents, string accounts, DebitAndCredits credit)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> Debit(string agents, string accounts, DebitAndCredits debit)
        {
            if (agents == null || accounts == null || debit==null) throw new ArgumentNullException(nameof(accounts));
            else
            {
                try
                {
                    var AgentExsisting = await _db.Agents.FindAsync(agents);
                    if (AgentExsisting == null)
                    {
                        return false;

                    }
                    else
                    {
                        Accounts foundAccount = await _db.Accounts.FindAsync(accounts);
                        //debit.DebitAndCreditTime= DateTime.Now;
                        foundAccount.DebitAndCredits.Add(debit);
                        _db.Agents.Update(AgentExsisting);
                        await _db.SaveChangesAsync();
                        return true;
                    }

                }
                catch (Exception e)
                {
                    _log.LogInformation(e.Message);
                    return false;
                }
            }
        }

        public async Task<Rates> GetRateAsync(string fromCurrency, string toCurrency)
        {
            if (fromCurrency != null && toCurrency != null)
            {
                try
                {
                    var fromCurrencyObject = await _db.Currencies.FindAsync(fromCurrency);
                    var toCurrencyObject = await _db.Currencies.FindAsync(toCurrency);
                    Rates foundRate = _db.Rates.Single(x => x.FromCurrencies == fromCurrencyObject && x.ToCurrencies == toCurrencyObject);
                    return foundRate;
                }
                catch (Exception e)
                {
                    _log.LogInformation(e.Message);
                    return null;
                }
            }
            return null;
        }
        //Customer
        public Customers FindCustomer(string customer)
        {
            try
            {
                var foundCustomer = _db.Customers.Single(x => x.MobileNo == customer);
                if (foundCustomer != null)
                {
                    return foundCustomer;
                }
                return null;
            }
            catch (Exception e)
            {
                _log.LogInformation(e.Message);
                return null;
            }
        }
        public Agents FindAgent(string agent)
        {
            try
            {
                var foundAgent = _db.Agents.Single(x => x.AgentCode == agent);
                if (foundAgent != null)
                {
                    return foundAgent;
                }
                return null;
            }
            catch (Exception e)
            {
                _log.LogInformation(e.Message);
                return null;
            }
        }
        public Accounts FindAccount(string account)
        {
            try
            {
                var foundAccount = _db.Accounts.Single(x => x.AccountCode == account);
                if (foundAccount != null)
                {
                    return foundAccount;
                }
                return null;
            }
            catch (Exception e)
            {
                _log.LogInformation(e.Message);
                return null;
            }
        }
        public DebitAndCredits PrepairDebitAndCreditDetails(DebitAndCredits debitOrCredits)
        {
            try
            {
                if (debitOrCredits == null) { throw new ArgumentNullException(nameof(debitOrCredits)); }
                else
                {
                    DebitAndCredits newDebitOrCredit = new DebitAndCredits()
                    {
                        DebitAndCreditDate = DateTime.Now,
                        //DebitAndCreditTime = DateTime.Now,
                        DebitOrCredit = debitOrCredits.DebitOrCredit,
                        Amount = debitOrCredits.Amount,
                        Commision = debitOrCredits.Commision,
                        Total = debitOrCredits.Total,
                    };
                    return newDebitOrCredit;
                }
            }
            catch (Exception e)
            {
                _log.LogInformation(e.Message);
                return null;
            }
        }

        public Customers PrepairCustomer(Customers customer)
        {
            try
            {
                if (customer == null) { throw new ArgumentNullException(nameof(customer));}
                else
                {
                    Customers foundCustomer = FindCustomer(customer.MobileNo);
                    if (foundCustomer != null) { return foundCustomer; }
                    else
                    {                       
                        Customers newCustomer = new Customers()
                        {
                            MobileNo = customer.MobileNo,
                            WhatsNo = customer.WhatsNo,
                            FullName = customer.FullName,
                            PaymentMethod = customer.PaymentMethod,
                            AccountName = customer.AccountName,
                            AccountNumber = customer.AccountNumber,
                        };
                        return newCustomer;
                    }
                }
            }
            catch (Exception e)
            {
                _log.LogInformation(e.Message);
                return null;
            }
        }
        public AgentDetails PrepairDebitOrCredit(AgentDetails agentDetails)
        {
            try
            {
                if (agentDetails == null) { throw new ArgumentNullException(nameof(agentDetails)); }
                else
                {
                    Agents foundAgent = FindAgent(agentDetails.AgentCode);
                    if (foundAgent != null) 
                    {
                        Accounts foundAccount = FindAccount(agentDetails.AccountCode);
                        if (foundAccount != null) 
                        {
                            foundAccount.DebitAndCredits.Add(agentDetails.DebitAndCredits);
                        }
                    }   
                }
                return agentDetails;
            }
            catch (Exception e)
            {
                _log.LogInformation(e.Message);
                return null;
            }
        }
       


        //Transaction
        public async Task<Transactions> CreateTransaction(Transactions transaction)
        {
            if (transaction == null) 
            {
                return null;
                throw new ArgumentNullException(nameof(transaction), "The Model Can't be null."); 
                
            }
            else
            {
                try
                {
                    Transactions curentTransaction = new Transactions()
                    {
                        TransactionDate = DateTime.UtcNow,
                        Sender = PrepairCustomer(transaction.Sender),
                        Beneficiary = PrepairCustomer(transaction.Beneficiary),
                        DebitDetails = PrepairDebitOrCredit(transaction.DebitDetails),
                        CreditDetails = PrepairDebitOrCredit(transaction.CreditDetails),
                        Rate=transaction.Rate,
                        Status="Unpaid"
                    };
                    _db.Transactions.Add(curentTransaction).GetDatabaseValues(); ;
                    _db.SaveChanges();
                    Console.WriteLine(curentTransaction.Id);
                    return curentTransaction;
                }
                catch (Exception e)
                {
                    _log.LogInformation(e.Message);
                    return null;
                }

            }
        }
        public async Task<List<Transactions>> GetTransactions()
        {
            try
            {
                List<Transactions> transactions = _db.Transactions.Select(u => new Transactions
                {
                    Id = u.Id,
                    TransactionDate = u.TransactionDate,
                    //TransactionTime = u.TransactionTime,
                    Sender = u.Sender,
                    Beneficiary = u.Beneficiary,
                    DebitDetails = u.DebitDetails,
                    CreditDetails = u.CreditDetails,
                    //Debit = u.Debit, 
                    //Credit = u.Credit,
                    Rate=u.Rate,
                    Status="Unpaid"
                }).ToList();
                return transactions;
            }
            catch (Exception e)
            {
                _log.LogInformation(e.Message);
                return null;
            }
        }

        public async Task<Transactions> GetTransactionById(int id)
        {
            try
            {
                Transactions foundTransaction = await _db.Transactions.FindAsync(id);
                return foundTransaction;
            }
            catch (Exception e)
            {
                _log.LogInformation(e.Message);
                return null;
            }
        }

    }
}
    