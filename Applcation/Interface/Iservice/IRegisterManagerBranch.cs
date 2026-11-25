using Applcation.Comman;
using Applcation.Feature.ManagerBranch.DTO;
using Domain.Entites;

namespace Applcation.Interface.Iservice
{
    public interface IRegisterManagerBranch
    {
        Task<Result<bool>> RegisterManagerBranches(RegisterManagerBranchDTO registerManagerBranchDTO, CancellationToken cancellationToken);
        Task<Result<List<GetAllManagerBranch>>> GetAllManagerBranches(CancellationToken cancellationToken);
       Task<Result<bool>> DeleteManagerBranch(string id, bool isDeleted,CancellationToken cancellationToken);
        Task<Result<bool>> UpdateManagerBranch(int id, UpdateManagerBranchDto updateManagerBranchDTO, CancellationToken cancellationToken);
    }
}
