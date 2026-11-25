using Applcation.Comman;
using Applcation.Feature.ManagerBranch.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applcation.Feature.ManagerBranch.Command.UpdateManager
{
    public class UpdateManagerCommand:IRequest<Result<bool>>
    {
        public int Id { get; set; }
        public UpdateManagerBranchDto UpdateManagerBranchDto { get; set; }
    }
}
