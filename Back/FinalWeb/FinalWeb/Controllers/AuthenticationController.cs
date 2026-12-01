using FinalWeb.Models.DTOs.Requests;
using FinalWeb.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace FinalWeb.Controllers
{
    [Route("api/authentication")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly IRestaurantService _restaurantService;

        public AuthenticationController(IConfiguration config, IRestaurantService restaurantService)
        {
            _config = config;
            _restaurantService = restaurantService;
        }

        [HttpPost("authenticate")]
        public IActionResult Authenticate(AuthenticationRequestDto authenticationRequestBody)
        {
            var restaurant = _restaurantService.ValidateRestaurant(authenticationRequestBody);
            if (restaurant is null)
                return Unauthorized();

            //armar el token
            var securityPassword = new SymmetricSecurityKey(
                Encoding.ASCII.GetBytes(_config["Authentication:SecretForKey"]!));                       //lee SecretForKey del appsettings y la pasa a bytes
            var credentials = new SigningCredentials(securityPassword, SecurityAlgorithms.HmacSha256);  //firma: con la secretKey y el algoritmo HS256

            var claimsForToken = new List<Claim>();                                 //los claims son datos en clave → valor que permiten guardar información del usuario
            claimsForToken.Add(new Claim("sub", restaurant.Id.ToString()));        //"sub" es una clave estándar para el id
            claimsForToken.Add(new Claim("given_name", restaurant.Name));         //given_name son las convenciones para nombre
            
            //se crea el token con toda la informacion previa
            var jwtSecurityToken = new JwtSecurityToken( 
                //payload
                _config["Authentication:Issuer"],
                _config["Authentication:Audience"],
                claimsForToken,
                DateTime.UtcNow,
                DateTime.UtcNow.AddDays(7),
                //con qué se firma
                credentials);

            //calcula la firma y pasa el token a string: header.payload.firma
            var tokenToReturn = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken); 
            return Ok(tokenToReturn);
        }
    }
}