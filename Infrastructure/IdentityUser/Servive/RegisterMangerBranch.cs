using Applcation.Comman;
using Applcation.Feature.ManagerBranch.DTO;
using Applcation.Interface.IRepository;
using Applcation.Interface.Iservice;
using Domain.Entites;
using Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;
using model;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Infrastructure.IdentityUser.Servive
{
    public class RegisterMangerBranch : IRegisterManagerBranch
    {
        private readonly IuniteOfWork _iuniteOfWork;
        private readonly UserManager<User> _userManager;
        private readonly IEmailService _emailService;
        private readonly ILogger<RegisterMangerBranch> _logger;

        public RegisterMangerBranch(IuniteOfWork iuniteOfWork, UserManager<User> userManager,IEmailService emailService,ILogger<RegisterMangerBranch>logger)
        {
            _iuniteOfWork = iuniteOfWork;
            _userManager = userManager;
            _emailService = emailService;
            _logger = logger;
        }

        public async Task<Result<bool>> DeleteManagerBranch(string id, bool isDeleted, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return Result<bool>.Failure("Manager branch ID is required.", ErrorType.validation);
            }
            if (isDeleted)
            {
                var managerBranch = await _iuniteOfWork.ManagerBranchRepository.GetManagerBranchByIdAsync(id, cancellationToken);
                if (managerBranch == null)
                {
                    return Result<bool>.Failure("Manager branch not found.", ErrorType.notfound);
                }
                managerBranch.IsDeleted = true;
                managerBranch.IsActive = false;
                _iuniteOfWork.ManagerBranchRepository.update(managerBranch);
                await _iuniteOfWork.SaveChangesAsync(cancellationToken);
                return Result<bool>.Success(true, "Manager branch deleted successfully.");
            }
            else
            {
                var managerBranch = await _iuniteOfWork.ManagerBranchRepository.GetManagerBranchByIdAsync(id, cancellationToken);
                if (managerBranch == null)
                {
                    return Result<bool>.Failure("Manager branch not found.", ErrorType.notfound);
                }
                managerBranch.IsDeleted = false;
                 _iuniteOfWork.ManagerBranchRepository.update(managerBranch);
                await _iuniteOfWork.SaveChangesAsync(cancellationToken);
                return Result<bool>.Success(true, "Manager branch restored successfully.");
            }
        }

        public async Task<Result<List<GetAllManagerBranch>>> GetAllManagerBranches(CancellationToken cancellationToken)
        {
            var AllManagerBranches = await _iuniteOfWork.ManagerBranchRepository.GetAllManagerBranchAcive(cancellationToken);
            var MapDto = AllManagerBranches.Select(mb => new GetAllManagerBranch
            {
                UserId = mb.UserId,
                FName = mb.FName,
                LName = mb.LName,
                UserName = mb.UserName,
                Email = mb.Email,
                IsActive = mb.IsActive,
                BranchName = mb.branch.Name
            }).ToList();
            return Result<List<GetAllManagerBranch>>.Success(MapDto, "Manager branches retrieved successfully.");
        }

        public async Task<Result<bool>> RegisterManagerBranches(RegisterManagerBranchDTO registerManagerBranchDTO, CancellationToken cancellationToken)
        {
            if(registerManagerBranchDTO == null)
            
                return Result<bool>.Failure("Invalid manager branch data.", ErrorType.validation);
            

            try
            {
                await _iuniteOfWork.BeginTransactionAsync(cancellationToken);

                var Password = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper() + "a1";
                var CreateUser = new User
                {
                    Email = registerManagerBranchDTO.Email,
                    FirstName = registerManagerBranchDTO.FName,
                    LastName = registerManagerBranchDTO.LName,
                    
                    UserName = registerManagerBranchDTO.UserName,
                    AccountTypes = AccountTypes.AcoountSetPassword,


                };
                var Result = await _userManager.CreateAsync(CreateUser, Password);
                if (!Result.Succeeded)
                {
                    var errors = Result.Errors.Select(e => e.Description).ToList();
                    await _iuniteOfWork.RollbackAsync(cancellationToken);
                    _logger.LogError("Failed to create manager branch user. Errors: {Errors}", string.Join(", ", errors));
                    return Result<bool>.Failure("Failed to create manager branch.", ErrorType.failure);
                }
                await _userManager.AddToRoleAsync(CreateUser, "Manager");

                var CraeteMangerBranch = new ManagerBranch
                {
                    UserId = CreateUser.Id,
                    FName = registerManagerBranchDTO.FName,
                    LName = registerManagerBranchDTO.LName,
                    UserName = registerManagerBranchDTO.UserName,
                    Email = registerManagerBranchDTO.Email,
                    IsActive = true,
                   BranchId = registerManagerBranchDTO.BranchId
                };
                await _iuniteOfWork.ManagerBranchRepository.AddAsync(CraeteMangerBranch);
             
              await  _iuniteOfWork.CommiteAsync(cancellationToken);
                var encodedEmail = Uri.EscapeDataString(CreateUser.Email);
                var link = $"https://your-frontend.com/reset-password" + $"?email={encodedEmail}";

                await _emailService.SendEmailAsync(CreateUser.Email, "ser Manager Branch Account Approved", $" Your manager branch account has been approved.\r\n\r\n Please click the following link to create your password:\r\n\r\n  {link}+ this is password only registery {Password}");


                return Result<bool>.Success(true, "Manager branch registered successfully.");


            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while registering the manager branch.");
                await _iuniteOfWork.RollbackAsync(cancellationToken);
                return Result<bool>.Failure($"An error occurred while registering the manager branch: {ex.Message}", ErrorType.failure);
            }
            
        }

        public async Task<Result<bool>> UpdateManagerBranch(int id, UpdateManagerBranchDto updateManagerBranchDTO, CancellationToken cancellationToken)
        {
            if (id<0)

                return Result<bool>.Failure("Invalid manager branch ID.", ErrorType.validation);

            var ManagerBranch = await _iuniteOfWork.ManagerBranchRepository.GetByidAsync(id);
            if(ManagerBranch == null)
                return Result<bool>.Failure("Manager branch not found.", ErrorType.notfound);

           
            var Branch = await _iuniteOfWork.BranchRepository.GetByidAsync(ManagerBranch.BranchId.Value);
            if (Branch == null)
                return Result<bool>.Failure("Branch not found.", ErrorType.validation);

            var FindUser = await _userManager.FindByIdAsync(ManagerBranch.UserId);
            if (FindUser == null)
                return Result<bool>.Failure("Manager user not found.", ErrorType.notfound);

            if(!string.IsNullOrWhiteSpace(updateManagerBranchDTO.Email)&&!string.Equals(updateManagerBranchDTO.Email,FindUser   .Email,StringComparison.OrdinalIgnoreCase))
            {
                var existingUser = await _userManager.FindByEmailAsync(updateManagerBranchDTO.Email);
                if (existingUser != null && existingUser.Id != FindUser.Id)
                {
                    return Result<bool>.Failure("Email is already in use by another user.", ErrorType.validation);
                }
            }

            try
            {
               await _iuniteOfWork.BeginTransactionAsync(cancellationToken);

                FindUser.FirstName = updateManagerBranchDTO.FName;
                FindUser.LastName = updateManagerBranchDTO.LName;
                FindUser.UserName = updateManagerBranchDTO.UserName;
                
               

                var token = await _userManager.GenerateChangeEmailTokenAsync(FindUser,updateManagerBranchDTO.Email);
                if (token==null)
                {
                 await  _iuniteOfWork.RollbackAsync(cancellationToken);
                    return Result<bool>.Failure("Failed to generate email change token.", ErrorType.failure);
                }
                ManagerBranch.BranchId = updateManagerBranchDTO.BranchId ?? ManagerBranch.BranchId;
              
                var EnCodedtoken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

                var ConfirmUrl ="https://localhost:7295/api/AuthUserr/ConfirmEmail";
                var query = QueryHelpers.AddQueryString(
                ConfirmUrl,
                new Dictionary<string, string>
                {
                    { "UserId", FindUser.Id },
                    { "Email", updateManagerBranchDTO.Email! },
                    { "Token", EnCodedtoken }
                });

                await _emailService.SendEmailAsync(
                    updateManagerBranchDTO.Email!,
                    "Confirm Email Change",$""" <h3>Confirm Your New Email</h3>   <p>Please click the link below to confirm your email change:</p><a href="{query}">Confirm Email Change</a>  """);
              await  _iuniteOfWork.CommiteAsync(cancellationToken);
                return Result<bool>.Success(true, "Manager branch updated successfully. Please check your email to confirm the email change.");
            }
            catch (Exception ex )
            {
                _logger.LogError(ex, "An error occurred while updating the manager branch.");
                await _iuniteOfWork.RollbackAsync(cancellationToken);
            }
            return Result<bool>.Failure("An error occurred while updating the manager branch.", ErrorType.failure);
        }
    }
}
