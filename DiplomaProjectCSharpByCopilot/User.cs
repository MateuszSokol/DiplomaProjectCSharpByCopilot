namespace UserLogin
{
    public class User
    {
        public string Username { get; }
        public string HashedPassword { get; }

        public User(string username, string hashedPassword)
        {
            Username = username;
            HashedPassword = hashedPassword;
        }
    }
}
