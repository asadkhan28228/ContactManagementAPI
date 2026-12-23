namespace ContactManagement.BLL.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(
            int userId,
            string fullName,
            string email,
            out DateTime expiresAt
        );
    }
}