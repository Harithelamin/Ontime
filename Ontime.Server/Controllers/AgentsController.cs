using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ontime.Server.DAL;

namespace Ontime.Server.Controllers
{
    [Produces("application/json")]
    [Route("api/[controller]")]
    public class AgentsController : Controller
    {
        private readonly IConfiguration _config;
        private readonly IAgentsRepository _db;
        private ILogger<AgentsController> _log;
        public AgentsController(IConfiguration config, IAgentsRepository db, ILogger<AgentsController> log)
        {
            _config = config;
            _db = db;
            _log = log;

        }
        [HttpPost]
        [AllowAnonymous]
        [Route("CreateAgent")]
        public async Task<ActionResult> CreateAgent(Agents agents)
        {
            if (agents!= null)
            {
                bool returOK = await _db.CreateAgent(agents);
                if (!returOK)
                {
                    _log.LogInformation("The agent could not be saved!");
                    return BadRequest("The agent could not be saved");
                }
                return Ok("The agent was saved");
            }
            _log.LogInformation("Error in input validation");
            return BadRequest("Error on server");
        }
        [HttpGet]
        [AllowAnonymous]
        [Route("GetAgents")]
        public async Task<ActionResult> GetAgents()
        {
            List<Agents> agents = await _db.GetAgents();
            return Ok(agents);
        }
        [HttpGet]
        [AllowAnonymous]
        [Route("GetAnAgent/{id}")]
        public async Task<ActionResult> GetAnAgent(string id)
        {
            if (id != null)
            {
                Agents agent = await _db.GetAnAgent(id);
                if (agent == null)
                {
                    _log.LogInformation("The agent not found");
                    _log.LogInformation($"Agent with id: {id} doesn't exist in the database.");
                    return NotFound("The agent not found");
                }
                return Ok(agent);
            }
            _log.LogInformation("Error in input validation");
            return BadRequest("Error on server");
        }
        [HttpGet]
        [AllowAnonymous]
        [Route("GetAccounts/{agent}")]
        public async Task<ActionResult> GetAccounts(string agent)
        {
            if (agent != null)
            {
                var accounts = await _db.GetAgentAccounts(agent);
                if (accounts == null)
                {
                    _log.LogInformation("The accounts not found");
                    return NotFound("The accounts not found");
                }
                return Ok(accounts);
            }
            _log.LogInformation("Error in input validation");
            return BadRequest("Error on server");
        }
        [HttpGet]
        [AllowAnonymous]
        [Route("GetAccountCurrencies/{account}")]
        public async Task<ActionResult> GetAccountCurrencies(string account)
        {
            if (account != null)
            {
                var currencies = await _db.GetAccountCurrencies(account);
                if (currencies == null)
                {
                    _log.LogInformation("The currencey not found");
                    return NotFound("The currencey not found");
                }
                return Ok(currencies);
            }
            _log.LogInformation("Error in input validation");
            return BadRequest("Error on server");
        }
        //Accounts
        [HttpPost]
        [AllowAnonymous]
        [Route("CreateAccount/{agent}/{curencey}")]
        public async Task<ActionResult> CreateAccount(string agent, string curencey, Accounts accounts)
        {
            if (agent != null)
            {
                bool returOK = await _db.CreateAccount(agent, curencey,accounts);
                if (!returOK)
                {
                    _log.LogInformation("The account could not be saved!");
                    return BadRequest("The account could not be saved");
                }
                return Ok("The account was saved");
            }
            _log.LogInformation("Error in input validation");
            return BadRequest("Error on server");
        }
        [HttpGet]
        [AllowAnonymous]
        [Route("GetRate/{fromCur}/{toCur}")]
        public async Task<ActionResult> GetRate(string fromCur, string toCur)
        {
            if (fromCur != null && toCur!=null)
            {
                var accounts = await _db.GetRateAsync(fromCur, toCur);
                if (accounts == null)
                {
                    _log.LogInformation("The rate not found");
                    return NotFound("The rate not found");
                }
                return Ok(accounts);
            }
            _log.LogInformation("Error in input validation");
            return BadRequest("Error on server");
        }

        //DebitAndCredit
        [HttpPost]
        [AllowAnonymous]
        [Route("Debit/{agent}/{account}")]
        public async Task<ActionResult> Debit(string agent, string accounts, DebitAndCredits debit)
        {
            if (agent != null)
            {
                bool returOK = await _db.Debit(agent, accounts, debit);
                if (!returOK)
                {
                    _log.LogInformation("The debit could not be saved!");
                    return BadRequest("The debit could not be saved");
                }
                return Ok("The debit was saved");
            }
            _log.LogInformation("Error in input validation");
            return BadRequest("Error on server");
        }
        [HttpPost]
        [AllowAnonymous]
        [Route("Credit/{id}")]
        public async Task<ActionResult> Credit(string id, string accounts, DebitAndCredits credit)
        {
            if (id != null)
            {
                bool returOK = await _db.Credit(id, accounts, credit);
                if (!returOK)
                {
                    _log.LogInformation("The credit could not be saved!");
                    return BadRequest("The credit could not be saved");
                }
                return Ok("The credit was saved");
            }
            _log.LogInformation("Error in input validation");
            return BadRequest("Error on server");
        }
        [HttpPost]
        [AllowAnonymous]
        [Route("CreateTransaction")]
        public async Task<ActionResult> CreateTransaction([FromBody]Transactions transaction)
        {
            Console.WriteLine(transaction);
            if (transaction != null)
            {
                Transactions returOK = await _db.CreateTransaction(transaction);
                if (returOK.Id==0)
                {                   
                    _log.LogInformation("The transaction could not be saved!");
                    return BadRequest("The transaction could not be saved");
                }
                _log.LogInformation("The transaction was saved!");
                _log.LogInformation(returOK.Status);
                return Ok(returOK);                
            }
            _log.LogInformation("Error in input validation");
            return BadRequest("Error on server");
        }

        [HttpGet]
        [AllowAnonymous]
        [Route("GetTransactions")]
        public async Task<ActionResult> GetTransactions()
        {
            List<Transactions> transactions = await _db.GetTransactions();
            return Ok(transactions);
        }
        [HttpGet]
        [AllowAnonymous]
        [Route("GetTransactionById/{id}")]
        public async Task<ActionResult> GetTransaction(int id)
        {
            if (id != null)
            {
                var curentTransaction= await _db.GetTransactionById(id);
                if (curentTransaction == null)
                {
                    _log.LogInformation("The transaction not found");
                    return NotFound("The transaction not found");
                }
                return Ok(curentTransaction);
            }
            _log.LogInformation("Error in input validation");
            return BadRequest("Error on server");
        }

    }
}
