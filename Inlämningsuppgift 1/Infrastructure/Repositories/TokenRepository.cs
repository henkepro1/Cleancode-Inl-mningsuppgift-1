using Inlämningsuppgift_1.Interfaces.IRepository;

namespace Inlämningsuppgift_1.Infrastructure.Repository
{
    public class TokenRepository : ITokenRepository
    {
        private readonly Dictionary<string, int> _tokens = new();

        public void StoreToken(string token, int userId)
        {
            _tokens[token] = userId;
        }

        public int? GetUserIdFromToken(string token)
        {
            if(_tokens.TryGetValue(token, out var id))
                return id;

            return null;
        }
    }
}
