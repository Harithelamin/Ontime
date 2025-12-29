using Microsoft.EntityFrameworkCore;

namespace Ontime.Server.DAL
{
    public class UserRepository : IUserRepository
    {
        private SystemContekst _db;
        private readonly ILogger<UserRepository> _log;

        public UserRepository(SystemContekst db, ILogger<UserRepository> log)
        {
            _db = db;
            _log = log;
        }

        public async Task<List<Users>> get()
        {
            try
            {
                List<Users> users = await _db.Users.Select(u => new Users
                {
                    UserName = u.UserName,
                    FullName = u.FullName,
                    PhoneNumber = u.PhoneNumber,
                    Email = u.Email,
                    //ImgPath = u.ImgPath,
                    Provider = u.Provider,
                    Role = u.Role,
                }).ToListAsync();
                return users;
            }
            catch (Exception e)
            {
                _log.LogInformation("Error...");
                _log.LogInformation(e.Message);
                return null;
            }
        }

        public async Task<Users> get(string username)
        {
            if (username != null)
            {
                try
                {
                    Users foundUser = await _db.Users.SingleAsync(x => x.UserName == username);                   
                    return foundUser;
                }
                catch (Exception e)
                {
                    _log.LogInformation(e.Message);
                    return null;
                }
            }
            return null;
        }
        public async Task<Users> uthorized(Users loginCredentials)
        {
            if (loginCredentials != null)
            {
                try
                {
                    Users foundUser = await get(loginCredentials.UserName);
                    if (foundUser != null)
                    {
                        //Users foundUser = await _db.Users.SingleAsync(x => x.UserName == "hassan");
                        string hash = ComputeHash.HashString(loginCredentials.Password, foundUser.Salt);
                        bool ok = hash.SequenceEqual(foundUser.PasswordHash);
                        if (ok)
                        {
                            var trustUser = new Users()
                            {
                                FullName = foundUser.UserName,
                                Provider = foundUser.Provider,
                                UserName = foundUser.UserName,
                                Role = foundUser.Role,
                            };
                            Console.WriteLine(trustUser.UserName, trustUser.FullName);
                            return trustUser;
                        }
                        return null;
                    }
                }
                catch (Exception e)
                {
                    _log.LogInformation(e.Message);
                    return null;
                }
            }
            return null;
        }

        public async Task<bool> register(Users user)
        {

            if (user == null) throw new ArgumentNullException(nameof(user));
            else
            {
                try
                {
                    var UserExsisting = await _db.Users.FindAsync(user.UserName);
                    if (UserExsisting == null)
                    {
                        var salt = ComputeHash.LagSalt();
                        var NewUser = new Users()
                        {
                            UserName = user.UserName,
                            FullName = user.FullName,
                            DateOfBirth = user.DateOfBirth,
                            Email = user.Email,
                            PhoneNumber = user.PhoneNumber,
                            //ImgPath = user.ImgPath,
                            Role = user.Role,
                            Provider = user.Provider,
                            Salt = salt,
                            PasswordHash = ComputeHash.HashString(user.Password, salt),                          
                        };
                        _db.Users.Add(NewUser);
                        await _db.SaveChangesAsync();
                        string id = NewUser.Id; // Yes it's here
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

        public async Task<bool> update(Users user)
        {
            try
            {
                var ExsistingUser = await _db.Users.FindAsync(user.UserName);
                if (ExsistingUser != null)
                {
                    var salt = ComputeHash.LagSalt();
                    //ExsistingUser.UserName = user.UserName;
                    ExsistingUser.FullName = user.FullName;
                    ExsistingUser.DateOfBirth = user.DateOfBirth;
                    ExsistingUser.Email = user.Email;
                    ExsistingUser.PhoneNumber = user.PhoneNumber;
                    ExsistingUser.Role = user.Role;
                    ExsistingUser.Provider = user.Provider;
                    ExsistingUser.Salt = salt;
                    ExsistingUser.PasswordHash = ComputeHash.HashString(user.Password, salt);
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
}
