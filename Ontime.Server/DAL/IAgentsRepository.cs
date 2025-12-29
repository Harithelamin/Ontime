namespace Ontime.Server.DAL
{
    public interface IAgentsRepository
    {
        //Agents
        Task<bool> CreateAgent(Agents agents);
        Task<List<Agents>> GetAgents();
        Task<bool> DeleteAgents(int id);
        Task<Agents> GetAnAgent(string id);
        Task<bool> UpdateAgent(Agents Agents);

        //Accounts
        Task<bool> CreateAccount(string id, string curencey, Accounts accounts);
        Task<List<Accounts>> GetAgentAccounts(string agent);
        Task<Currencies> GetAccountCurrencies(string account);

        //Rates
        Task<Rates> GetRateAsync(string fromCurrency, string toCurrency);

        //DebitAndCtedit
        Task<bool> Credit(string agents, string accounts, DebitAndCredits debit);
        Task<bool> Debit(string agents, string accounts, DebitAndCredits debit);

        //Transaction
        Task<Transactions> CreateTransaction(Transactions transactions);
        Task<List<Transactions>> GetTransactions();
        Task<Transactions> GetTransactionById( int id);
    }
}
