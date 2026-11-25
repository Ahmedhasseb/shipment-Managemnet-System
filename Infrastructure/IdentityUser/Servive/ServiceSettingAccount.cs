using Applcation.Comman;
using Applcation.Interface.IRepository;
using Applcation.Interface.Iservice;
using Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using model;
using System.Text;

namespace Infrastructure.IdentityUser.Servive
{
    public class ServiceSettingAccount : IServiceSettingAccount
    {
        private readonly UserManager<User> _userManager;
        private readonly IuniteOfWork _iuniteOfWork;

        public ServiceSettingAccount(UserManager<User> userManager,IuniteOfWork iuniteOfWork )
        {
            _userManager = userManager;
            _iuniteOfWork = iuniteOfWork;
        }

        public async Task<Result<bool>> ConfirmEmail(string UserId, string newEmail, string token,CancellationToken cancellationToken)
        {
            if(UserId == null||newEmail == null||token == null)
            {
                return  Result<bool>.Failure("UserId, newEmail, and token are required.", ErrorType.validation);
            }
            var FindUser = await _userManager.FindByIdAsync(UserId);
            if (FindUser == null)
            {
                return Result<bool>.Failure("User not found.", ErrorType.notfound);
            }
            var GetManagerbranchById=await _iuniteOfWork.ManagerBranchRepository.GetManagerBranchByIdAsync(FindUser.Id,cancellationToken);
            if (GetManagerbranchById == null)
            
                return Result<bool>.Failure("Manager branch not found.", ErrorType.notfound);
            try
            {
                var decodeToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));
                GetManagerbranchById.Email = newEmail;
                await _iuniteOfWork.BeginTransactionAsync(cancellationToken);
                var result = await _userManager.ChangeEmailAsync(FindUser, newEmail, token);
            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                return Result<bool>.Failure("Email confirmation failed.", ErrorType.failure, errors);
            }
           await _iuniteOfWork.CommiteAsync(cancellationToken);  

                return result.Succeeded ? Result<bool>.Success(true, "Email confirmed successfully.") : Result<bool>.Failure("Email confirmation failed.", ErrorType.failure);

            }
            catch (Exception ex)
            {

             await  _iuniteOfWork.RollbackAsync(cancellationToken);
                return Result<bool>.Failure($"An error occurred: {ex}", ErrorType.failure);
            }
            
           
        }

        public async Task<Result<bool>> RestartPaswword(string email, string newPassword)
        {
            if (email == null)
               return Result<bool>.Failure("Email is required.", ErrorType.validation);
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null) return Result<bool>.Failure("User not found.", ErrorType.notfound);
            var toklen = await _userManager.GeneratePasswordResetTokenAsync(user);
          var result=  await _userManager.ResetPasswordAsync(user, toklen, newPassword);
            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                return Result<bool>.Failure("Password reset failed.", ErrorType.failure, errors);
            }
            user.AccountTypes=AccountTypes.AccountActive;
          await  _userManager.UpdateAsync(user);
            return Result<bool>.Success(true,"Password reset successfully.");
        }
    }
}
