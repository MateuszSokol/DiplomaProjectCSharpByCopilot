namespace UserLogin
{
    public class AuthService
    {
        private readonly User storedUser;

        public AuthService(User user)
        {
            storedUser = user;
        }

        public bool Authenticate(string username, string password)
        {
            string hashedInput = PasswordUtils.HashPassword(password);

            return storedUser.Username == username &&
                   storedUser.HashedPassword == hashedInput;
        }
    }
}
