namespace Minimal_API.Auth.Security
{
    public class PasswordHasher
    {
        //private readonly int _saltSize;
        //private readonly int _hashSize;
        //private readonly int _iterations;
        public string Hash(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public bool Verify(string password, string hash)
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }
    }
}
