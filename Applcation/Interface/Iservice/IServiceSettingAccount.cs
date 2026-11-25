using Applcation.Comman;

namespace Applcation.Interface.Iservice
{
    public interface IServiceSettingAccount
    {
        Task<Result<bool>> RestartPaswword(string email, string newPassword);
        Task<Result<bool>>ConfirmEmail(string UserId,string newEmail,string token,CancellationToken cancellationToken);
    }
}
