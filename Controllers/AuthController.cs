using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using WebApiOperaSimphony.DTOs;
using WebApiOperaSimphony.Interfaces;
using WebApiOperaSimphony.Service;
using static System.Net.Mime.MediaTypeNames;

namespace WebApiOperaSimphony.Controllers
{
    [ApiController]
    [Route("integracao-opera-simphony")]
    public class AuthController : ControllerBase
    {
        private readonly TokenService _tokenService;
        private readonly IConfiguration _config;
        private readonly OperaInterface _OperaInterface;

        public AuthController(TokenService tokenService,IConfiguration config, OperaInterface OperaInterface)
        {
            _tokenService = tokenService;
            _config = config;
            _OperaInterface = OperaInterface;
        }

        [HttpPost]
        [Route("login")]
        public async Task<ActionResult<string>> AuthenticateAsync([FromBody] UsuarioDTO User)
        {
            var section = _config.GetSection("User");

            if (section == null || section.AsEnumerable().Count() == 0 || !section.GetSection(User.User).Exists()) 
            {
                return BadRequest(new { Message = "Verifique usuario e senha." });
            }

            var userDTO = section.GetRequiredSection(User.User).Get<UsuarioDTO>();

            if (User.User == userDTO.User && User.Pwd == userDTO.Pwd)
            {
                var token = _tokenService.GerarToken(userDTO);
                if (token == null || token.IsOk == false)
                {
                    return BadRequest(new { Message = "Foram encontrados erros na requisição POST.", Exception = token.Error });
                }
                else
                {
                    return Ok(new { token = token.Data[0].ToString() });
                }
            }

            return BadRequest(new { Message = "Verifique usuario e senha." });

        }

        [HttpGet]
        [Route("getdata")]
        [Authorize(Roles = "AuthGet")]
        public async Task<ActionResult<string>> GetDataAsync(string resort, string uhpm)
        {
            if ((resort != null && uhpm != null) && (resort != "" && uhpm != ""))
            {
                var result = _OperaInterface.GetData(resort, uhpm);
                if (result == null || result.IsOk == false)
                {
                    return BadRequest(new { Message = "Foram encontrados erros na requisição GET.", Exception = result.Error });
                }
                else
                {
                    return Ok(result.Data.Count == 0 ? "{}" : result.Data);
                }
            }
            return BadRequest(new { Message = "Foram encontrados erros na requisição GET, Verifique a querystring URL." });
        }
    }
}
