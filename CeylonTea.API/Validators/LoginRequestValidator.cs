using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CeylonTea.API.Models.DTOs.Auth;
using FluentValidation;

namespace CeylonTea.API.Validators
{
    public class LoginRequestValidator : AbstractValidator<LoginRequest>
    {
        public LoginRequestValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is Required!")
                .EmailAddress().WithMessage("Invalid email format");
            
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is Required!");
        }
    }
}