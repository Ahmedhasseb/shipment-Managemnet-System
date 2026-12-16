namespace Applcation.Feature.ManagerBranch.DTO
{
    public sealed record class RegisterManagerBranchDTO
    {
        public string FName { get; set; }
        public string LName { get; set; }
        public string PhoneNumber { get; set; }
        public string UserName { get; set
                ; }
        public string Email { get; set; }
        public int BranchId { get; set; }


    }
}
