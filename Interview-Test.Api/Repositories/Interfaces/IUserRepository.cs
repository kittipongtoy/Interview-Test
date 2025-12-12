using Interview_Test.Infrastructure.Models;
using Interview_Test.Models;
using Microsoft.AspNetCore.Mvc;

namespace Interview_Test.Repositories.Interfaces;

public interface IUserRepository
{
    Task<List<UserModel>> GetAllUser();
    Task<IActionResult> GetUserById(string id);
    Task<IActionResult> CreateUser(UserRequestDTO.userModel user);
}