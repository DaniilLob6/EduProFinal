namespace EduProFinal.Services
{
    public class AuthService
    {
        public Models.Role TryAuth(string login, string password)
        {
            return new Models.Role { Id = 2, Name = "Менеджер" };
        }
    }
}