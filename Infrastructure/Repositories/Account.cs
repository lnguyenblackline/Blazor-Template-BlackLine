using Application.DTO.Request.ActivityTracker;
using Application.DTO.Request.Identity;
using Application.DTO.Response;
using Application.DTO.Response.ActivityTracker;
using Application.DTO.Response.Identity;
using Application.Extensions.Identity;
using Application.Interfaces.Identity;
using Domain.Entities.ActivityTracker;
using Infrastructure.DataAccess;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class Account(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, AppDbContext dbContext)
        : IAccount
    {
        public async Task<ServiceResponse> CreateUserAsync(CreateUserRequestDTO model)
        {
            var user = await FindUserByEmail(model.Email);
            if (user != null)
                return new ServiceResponse(false, "User already existed");
            var newUser = new ApplicationUser
            {
                UserName = model.Email,
                PasswordHash = model.Password, 
                Email = model.Email, 
                Name = model.Name
            };
            var res = CheckResult(await userManager.CreateAsync(newUser, model.Password));
            if (!res.Flag)
                return res;
            else
                return await CreateUserClaims(model);
        }

    

        public async Task<IEnumerable<GetUserWithClaimResponseDTO>> GetUserWithClaimsAsync()
        {
            var userList = new List<GetUserWithClaimResponseDTO>();
            var allUsers = await userManager.Users.ToListAsync();
            if (allUsers.Count == 0) return userList;
            foreach(var user in allUsers)
            {
                var currentUser = await userManager.FindByIdAsync(user.Id);
                var getCurrentUserClaims = await userManager.GetClaimsAsync(currentUser);
                if (getCurrentUserClaims.Any())
                {
                    userList.Add(new GetUserWithClaimResponseDTO
                    {
                        UserId = user.Id,
                        Email = getCurrentUserClaims.FirstOrDefault(_ => _.Type == ClaimTypes.Email)?.Value,
                        RoleName = getCurrentUserClaims.FirstOrDefault(_ => _.Type == ClaimTypes.Role)?.Value,
                        Name = getCurrentUserClaims.FirstOrDefault(_ => _.Type == "Name")?.Value,
                        ManageUser = Convert.ToBoolean(getCurrentUserClaims.FirstOrDefault(_ => _.Type == "ManageUser")?.Value),
                        Create = Convert.ToBoolean(getCurrentUserClaims.FirstOrDefault(_ => _.Type == "Create")?.Value),
                        Update = Convert.ToBoolean(getCurrentUserClaims.FirstOrDefault(_ => _.Type == "Update")?.Value),
                        Delete = Convert.ToBoolean(getCurrentUserClaims.FirstOrDefault(_ => _.Type == "Delete")?.Value),
                        Read = Convert.ToBoolean(getCurrentUserClaims.FirstOrDefault(_ => _.Type == "Read")?.Value),
                    });
                }
            }
            return userList;
        }

        public async Task<ServiceResponse> LoginAsync(LoginUserRequestDTO model)
        {
            var user = await FindUserByEmail(model.Email);
            if (user is null) return new ServiceResponse(false, "User Not Found");
            var verifyPassword = await signInManager.CheckPasswordSignInAsync(user, model.Password, false);
            if (!verifyPassword.Succeeded) return new ServiceResponse(false, "Incorrect vefifyPassword");
            var res = await signInManager.PasswordSignInAsync(user, model.Password, false, false);
            if (!res.Succeeded)
                return new ServiceResponse(false, "Unknow error occured while logging you in");
            else
                return new ServiceResponse(true, null);
        }

        public async Task SetUpAsync()
        {
            // For testing purpose, we will create an admin user.
            await CreateUserAsync(new CreateUserRequestDTO
            {
                Name = "Administrator",
                Email = "admin@admin.com",
                Password = "Admin@123",
                Policy = Policy.AdminPolicy
            });
        }

        public async Task<ServiceResponse> UpdateUserAsync(ChangeUserClaimRequestDTO model)
        {
            var user = await userManager.FindByIdAsync(model.UserId);
            if (user == null) return new ServiceResponse(false, "User Not Found");
            var oldUserClaims = await userManager.GetClaimsAsync(user);
            Claim[] newUserClaims = [
                    new(ClaimTypes.Email, user.Email!),
                    new(ClaimTypes.Role, model.RoleName),
                    new("Name", model.Name),
                    new("Create", model.Create.ToString()),
                    new("Update", model.Update.ToString()),
                    new("Delete", model.Delete.ToString()),
                    new("Read", model.Read.ToString()),
                    new("ManageUser", model.ManageUser.ToString())
                ];
            var result = await userManager.RemoveClaimsAsync(user, oldUserClaims);
            var res = CheckResult(result);
            if (!res.Flag)
                return new ServiceResponse(false, res.Message);

            var addNewClaims = await userManager.AddClaimsAsync(user, newUserClaims);
            var outcome = CheckResult(addNewClaims);
            if (outcome.Flag)
                return new ServiceResponse(true, "User updated");
            else
                return outcome;
        }

        #region Local methods. 
        private ServiceResponse CheckResult(IdentityResult identityResult)
        {
            if (identityResult.Succeeded) return new ServiceResponse(true, null);
            var errors = identityResult.Errors.Select(_ => _.Description);
            return new ServiceResponse(false, string.Join(Environment.NewLine, errors));
        }

        private async Task<ApplicationUser> FindUserByEmail(string email)
        {
            return await userManager.FindByEmailAsync(email) ?? null!;
        }

        private async Task<ApplicationUser> FindUserById(string id)
            => await userManager.FindByIdAsync(id) ?? null!;

        private async Task<ServiceResponse> CreateUserClaims(CreateUserRequestDTO model)
        {
            if (string.IsNullOrEmpty(model.Policy)) return new ServiceResponse(false, "Empty policy");
            Claim[] userClaims = [];
            if(model.Policy.Equals(Policy.AdminPolicy, StringComparison.OrdinalIgnoreCase))
            {
                userClaims = [
                    new Claim(ClaimTypes.Email, model.Email),
                    new Claim(ClaimTypes.Role, "Admin"),
                    new Claim("Name", model.Name),
                    new Claim("Create", "true"),
                    new Claim("Update", "true"),
                    new Claim("Delete", "true"),
                    new Claim("Read", "true"),
                    new Claim("ManageUser", "true")
                    ];
            }else if(model.Policy.Equals(Policy.ManagerPolicy, StringComparison.OrdinalIgnoreCase))
            {
                userClaims = [
                   new Claim(ClaimTypes.Email, model.Email),
                    new Claim(ClaimTypes.Role, "Manager"),
                    new Claim("Name", model.Name),
                    new Claim("Create", "true"),
                    new Claim("Update", "true"),
                    new Claim("Delete", "false"),
                    new Claim("Read", "true"),
                    new Claim("ManageUser", "false")
                   ];
            }
            else if (model.Policy.Equals(Policy.UserPolicy, StringComparison.OrdinalIgnoreCase))
            {
                userClaims = [
                   new Claim(ClaimTypes.Email, model.Email),
                    new Claim(ClaimTypes.Role, "User"),
                    new Claim("Name", model.Name),
                    new Claim("Create", "false"),
                    new Claim("Update", "false"),
                    new Claim("Delete", "false"),
                    new Claim("Read", "false"),
                    new Claim("ManageUser", "false")
                   ];
            }

            var res = CheckResult(await userManager.AddClaimsAsync(await FindUserByEmail(model.Email), userClaims));
            if (res.Flag)
                return new ServiceResponse(true, "User created");
            else
                return res;
        }
        #endregion

        public async Task SaveActivityAsync(ActivityTrackerRequestDTO model)
        {
            dbContext.ActivityTracker.Add(model.Adapt(new Tracker()));
            await dbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<ActivityTrackerResponseDTO>> GetActivitiesAsync()
        {
            var list = new List<ActivityTrackerResponseDTO>();
            var data = (await dbContext.ActivityTracker.ToListAsync()).Adapt<List<ActivityTrackerResponseDTO>>();
            foreach (var activity in data)
            {
                activity.UserName = (await FindUserById(activity.UserId)).Name;
                list.Add(activity);
            }
            return list;
        }
    }
}