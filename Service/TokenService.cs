using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebApiOperaSimphony.DTOs;
using WorkerOperaCloud.Models;

namespace WebApiOperaSimphony.Service
{
    public class TokenService
    {
        ConfigToken _configToken;
        public TokenService(ConfigToken configToken)
        {
            _configToken = configToken; 
        }
        public ResponseDtoWithData<string> GerarToken(UsuarioDTO usuario)
        {
            try 
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.UTF8.GetBytes(_configToken.GetSecret());
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new[]
                    {
                        new Claim(ClaimTypes.Name, usuario.User),
                        new Claim(ClaimTypes.Role, usuario.Role)
                    }),
                    Expires = DateTime.UtcNow.AddHours(1),
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha512Signature),
                };

                var token = tokenHandler.WriteToken(tokenHandler.CreateToken(tokenDescriptor));
                var retorno = new[]{ token };

                return new ResponseDtoWithData<string>
                {
                    IsOk = true,
                    Data = retorno.ToList()
                };

            }
            catch(Exception ex)
            {
                return new ResponseDtoWithData<string>
                {
                    IsOk = false,
                    Error = $"{ex.Message} \n\n StackTrace: {ex.StackTrace}"
                };
            }          
        }
    }
}
