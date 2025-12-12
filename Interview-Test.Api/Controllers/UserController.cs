using Interview_Test.Infrastructure.Models;
using Interview_Test.Repositories;
using Interview_Test.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

#pragma warning disable CS8602 // Dereference of a possibly null reference.
namespace Interview_Test.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserRepository _userRepository;

    public UserController(IUserRepository userRepository)
    { 
        _userRepository = userRepository;
    }

    [HttpPost("GetUserList")]
    public async Task<IActionResult> GetUserList([FromBody] DataTablesRequest request)
    {
        var Getdb = await _userRepository.GetAllUser();
        var db = Getdb.Select(x => new
        {
            id = x.Id,
            userId = x.UserId,
            userName = x.Username,
            name = x.UserProfile.FirstName + " " + x.UserProfile.LastName,
            age = x.UserProfile.Age,
            roles = x.UserRoleMappings.Count(m => m.Role != null),
            permissions = x.UserRoleMappings
                .Where(m => m.Role != null && m.Role.Permissions != null)
                .SelectMany(m => m.Role.Permissions)
                .Count()
        })
        .ToList();

        int totalRecords = db.Count;
        if (!string.IsNullOrEmpty(request.Search?.Value))
        {
            var search = request.Search.Value.Trim().ToLower();

            db = db.Where(x =>
                x.userId.ToLower().Contains(search) ||
                x.userName.ToLower().Contains(search) ||
                x.name.ToLower().Contains(search) ||
                x.age.ToString().Contains(search) ||
                x.roles.ToString().Contains(search) ||
                x.permissions.ToString().Contains(search)
            ).ToList();
        }
        int filteredRecords = db.Count;
        string? columnName = null;

        // ป้องกัน index error
        if (request.Order != null && request.Order.Count > 0)
        {
            int columnIndex = request.Order[0].Column;
            if (columnIndex >= 0 && columnIndex < request.Columns.Count)
            {
                var dtColumn = request.Columns[columnIndex].Data;
                // map เฉพาะ column ที่มี property จริง
                var columnMap = new Dictionary<string, string>()
                {
                    { "userId", "userId" },
                    { "userName", "userName" },
                    { "name", "name" },
                    { "age", "age" },
                    { "roles", "roles" },
                    { "permissions", "permissions" }
                };
                if (dtColumn != null && columnMap.ContainsKey(dtColumn))
                    columnName = columnMap[dtColumn];
            }
        }

        // ถ้าชื่อ column ถูกต้อง → sort
        if (!string.IsNullOrEmpty(columnName))
        {
            var sortDirection = request.Order[0].Dir;

            var prop = typeof(object).GetType(); // dummy

            if (sortDirection == "asc")
            {
                db = db.OrderBy(x => x.GetType().GetProperty(columnName).GetValue(x, null))
                       .ToList();
            }
            else
            {
                db = db.OrderByDescending(x => x.GetType().GetProperty(columnName).GetValue(x, null))
                       .ToList();
            }
        }

        var data = db
            .Skip(request.Start)
            .Take(request.Length)
            .ToList();

        return Ok(new
        {
            draw = request.Draw,
            recordsTotal = totalRecords,
            recordsFiltered = filteredRecords,
            data = data
        });
    }

    public class DataTablesRequest
    {
        public int Draw { get; set; }
        public int Start { get; set; }
        public int Length { get; set; }
        public Search? Search { get; set; }
        public List<Order>? Order { get; set; }
        public List<Column>? Columns { get; set; }
    }

    public class Search
    {
        public string Value { get; set; }
        public bool Regex { get; set; }
    }

    public class Order
    {
        public int Column { get; set; }
        public string Dir { get; set; }
    }

    public class Column
    {
        public string Data { get; set; }
        public string Name { get; set; }
        public bool Searchable { get; set; }
        public bool Orderable { get; set; }
        public Search Search { get; set; }
    }

    [HttpGet("GetUserById/{id}")]
    public async Task<IActionResult> GetUserById(string id)
    {
        //Todo: Implement this method
        return await _userRepository.GetUserById(id);
    }
    
    [HttpPost("CreateUser")]
    public async Task<IActionResult> GetUserById([FromBody] UserRequestDTO.userModel user)
    {
        //Todo: Implement this method
        return await _userRepository.CreateUser(user);
    }
}