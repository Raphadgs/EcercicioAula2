using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EcercicioAula2.Entities;
using FluentValidation;
using FluentValidation.Validators;

namespace EcercicioAula2.Validators
{
    //Classe para validação da entidade Employee
    public class EmployeeValidator : AbstractValidator<Employee>
    {
        public EmployeeValidator() 
        { 
            //Validação do campo Nome
            RuleFor(e=>e.Nome)
                .NotEmpty().WithMessage("O nome do funcionário é obrigatório.")
                .MinimumLength(10).WithMessage("O nome do funcionário deve ter no mínimo 10 caracteres.")
                .MaximumLength(150).WithMessage("O nome do funcionário deve ter no máximo 150 caracteres.");
            //Validação do campo Matricula
            RuleFor(e=>e.Matricula)
                .NotEmpty().WithMessage("A matrícula do funcionário é obrigatória.")
                .Matches("^[0-9]{6}$").WithMessage("A matrícula do funcionário deve conter exatamente 6 dígitos.");
            //Validação do campo Cpf
            RuleFor(e=>e.Cpf)
                .NotEmpty().WithMessage("O CPF do funcionário é obrigatório.")
                .Matches(@"^[0-9]{11}$").WithMessage("O CPF do funcionário deve conter exatamente 11 dígitos.");
        }
    }
}
