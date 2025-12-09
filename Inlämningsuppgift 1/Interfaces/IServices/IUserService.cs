using Inlämningsuppgift_1.Domain.Entities;

namespace Inlämningsuppgift_1.Interfaces.IServices
{
    public interface IUserService
    {
        bool Register(string username, string password, string email);
        string Login(string username, string password);
        User GetUserByToken(string token);
    }


}
