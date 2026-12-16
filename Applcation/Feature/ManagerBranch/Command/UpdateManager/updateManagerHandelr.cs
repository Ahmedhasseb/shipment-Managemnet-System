using Applcation.Comman;
using Applcation.Interface.Iservice;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applcation.Feature.ManagerBranch.Command.UpdateManager
{
    public class updateManagerHandelr(IRegisterManagerBranch _registerManagerBranch) : IRequestHandler<UpdateManagerCommand, Result<bool>>
    {
        public async Task<Result<bool>> Handle(UpdateManagerCommand request, CancellationToken cancellationToken)
        {
            return await _registerManagerBranch.UpdateManagerBranch(request.Id, request.UpdateManagerBranchDto, cancellationToken);
        }
    }
}
