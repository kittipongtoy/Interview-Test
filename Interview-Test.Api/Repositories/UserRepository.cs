using Interview_Test.Infrastructure;
using Interview_Test.Infrastructure.Models;
using Interview_Test.Models;
using Interview_Test.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Interview_Test.Repositories;

public class UserRepository : IUserRepository
{
    private readonly InterviewTestDbContext _context;

    public UserRepository(InterviewTestDbContext context)
    {
        _context = context;
    }

    public async Task<List<UserModel>> GetAllUser()
    {
        return await _context.UserTb
            .Include(x=>x.UserProfile)
            .Include(x=>x.UserRoleMappings)
            .ThenInclude(x=>x.Role)
            .ThenInclude(x=>x.Permissions)
            .ToListAsync();
    }

    public async Task<IActionResult> GetUserById(string id)
    {
        //Todo: Implement this method
        var db = await _context.UserTb.Select(x=> new
        { 
            id = x.Id,
            userId = x.UserId,
            username = x.Username,
            name = x.UserProfile.FirstName + " " + x.UserProfile.LastName,
            age = x.UserProfile.Age == null ? "N/A" : x.UserProfile.Age.ToString(),
            role = x.UserRoleMappings.Where(urm => urm.Role != null && urm.Role.Permissions != null).Select(urm => new
            { 
                roleId = urm.Role.RoleId,
                rolename = urm.Role.RoleName
            }).ToList(),
            permission = x.UserRoleMappings.Where(x=> x.Role != null && x.Role.Permissions != null).SelectMany(m=>m.Role.Permissions).ToList()
        }).FirstOrDefaultAsync(x => x.id.ToString().ToLower().Contains(id.ToLower()));
        return new JsonResult(db);
    }

    public async Task<IActionResult> CreateUser(UserRequestDTO.userModel user)
    {
        //Todo: Implement this method
        UserProfileModel userProfileModel = new UserProfileModel();
        List<UserRoleMappingModel> userRoleMappingModel = new List<UserRoleMappingModel>();

        try
        {
            var lastUser = Data.Users.OrderByDescending(x => x.UserId).FirstOrDefault();
            int nextNumber = 1;
            if (lastUser != null)
            {
                string numberPart = lastUser.UserId.Replace("user", "");
                nextNumber = int.Parse(numberPart) + 1;
            }

            userProfileModel.FirstName = "John";
            userProfileModel.LastName = "Smith";
            userProfileModel.Age = null;

            userRoleMappingModel.Add(new UserRoleMappingModel
            {
                Role = new()
                { 
                    //RoleId = 1,
                    RoleName = "pick operation",
                    Permissions = new List<PermissionModel>()
                    {
                        new()
                        {
                            Permission = "3-01-printing-label"
                        },
                        new()
                        {
                            Permission = "1-04-picking-report"
                        },
                        new()
                        {
                            Permission = "1-01-picking-info"
                        },
                        new()
                        {
                            Permission = "1-03-picking-confirm"
                        },
                        new()
                        {
                            Permission = "1-02-picking-start"
                        }
                    }
                }
            });

            UserModel userModel = new UserModel();
            userModel.Id = Guid.NewGuid();
            userModel.UserId = "user" + nextNumber.ToString("00");
            userModel.Username = user.username!;
            userModel.UserProfile = userProfileModel;
            userModel.UserRoleMappings = userRoleMappingModel;

            _context.UserTb.Add(userModel);
            await _context.SaveChangesAsync();
            return new JsonResult("success");
        }
        catch (Exception ex)
        { 
            return new JsonResult(ex.Message);
        }
    }
}