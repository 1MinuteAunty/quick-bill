namespace Services;
using Models.Api;

public class JwtService(IConfiguration configuration)
{
    public async Task<LoginResponseModel?> Authenticate(LoginRequestModel requestModel)
    {
        if (requestModel.Email == "krupalvasani222@gmail.com")
        {
            
        }
        else
        {
            return null;
        }
    }
}