using Applcation.Feature.ManagerBranch.DTO;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Applcation.Feature.ManagerBranch.Command.UpdateManager
{
    internal class UpdateManagerVailditor:AbstractValidator<UpdateManagerCommand>
    {
        public UpdateManagerVailditor()
        {
            RuleFor(x => x).Must(x=>x.UpdateManagerBranchDto!=null).WithMessage("UpdateManagerBranchDto is required");
            RuleFor(x => x.UpdateManagerBranchDto.FName).NotEmpty().MinimumLength(3).MaximumLength(100).WithMessage("First name is required");
            RuleFor(x => x.UpdateManagerBranchDto.UserName).NotEmpty().MinimumLength(3).MaximumLength(100).WithMessage("User name is required");
            RuleFor(x=>x.UpdateManagerBranchDto.Email).Must(x=>!string.IsNullOrWhiteSpace(x)).WithMessage("Email is required").EmailAddress().WithMessage("Invalid email format ");
            RuleFor(x => x.UpdateManagerBranchDto.BranchId).NotEmpty().GreaterThan(0).WithMessage("BranchId is required");
            RuleFor(x => x.UpdateManagerBranchDto.LName).NotEmpty().MinimumLength(3).MaximumLength(100).WithMessage("Last name is required");
            
        }
    }
}
