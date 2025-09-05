
using BookCart.Models;

namespace BookCart.Services;

public interface ITokenService
{
    string CreateToken(User user);
}
