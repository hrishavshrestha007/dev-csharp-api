using System;

namespace BetApi.Models.Dtos.Auth
{
    public class LoginReqDto
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
