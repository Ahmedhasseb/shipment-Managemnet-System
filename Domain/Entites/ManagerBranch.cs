using Domain.Entites.BaseClass;

namespace Domain.Entites
{
    public class ManagerBranch : BaseEntity
    {


        public string UserId { get; set; }
        public string FName { get; set; }
        public string LName { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }=false;
        public int? BranchId { get; set; }
        public Branch branch { get; set; }
    }
}
