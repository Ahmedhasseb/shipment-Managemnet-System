using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applcation.Feature.ManagerBranch.Command.CreateManager
{
    public class RegisterManagerVailditor:AbstractValidator<RegisterManagerCommand>
    {
        public RegisterManagerVailditor()
        {
            RuleFor(x => x.RegisterManagerBranch).NotNull().WithMessage("RegisterManagerBranch cannot be null");
            RuleFor(x=>x.RegisterManagerBranch.FName).NotEmpty().MinimumLength(3).MaximumLength(100).WithMessage("First name is required");
            RuleFor(x=>x.RegisterManagerBranch.LName).NotEmpty().MinimumLength(3).MaximumLength(100).WithMessage("Last name is required");
            RuleFor(x=>x.RegisterManagerBranch.Email).NotEmpty().EmailAddress().WithMessage("Email is required");
            RuleFor(x=>x.RegisterManagerBranch.UserName).NotEmpty().MinimumLength(3).MaximumLength(100).WithMessage("User name is required");
            RuleFor(x=>x.RegisterManagerBranch.BranchId).NotEqual(0).GreaterThan(0).WithMessage("Branch ID is required");
        }
    }
}
