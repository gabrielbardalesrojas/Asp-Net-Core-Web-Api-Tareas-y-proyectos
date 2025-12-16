using TareaAPI.Models;

namespace TareaAPI.Services
{
    public interface IJwtService
    {
        string GenerateToken(Usuario usuario);
    }
}