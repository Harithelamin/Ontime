namespace Ontime.Server.DAL
{
    public interface IUserRepository
    {
        Task<List<Users>> get();
        Task<Users> get(string username);
        Task<Users> uthorized(Users loginCredentials);
        Task<bool> register(Users user);
        Task<bool> update(Users user);
    }
}
