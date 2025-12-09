namespace Inlämningsuppgift_1.Interfaces.IRepository
{
    public interface ITokenRepository
    {
        void StoreToken(string token, int userId);
        int? GetUserIdFromToken(string token);
    }

}
