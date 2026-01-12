using DemoTest_NguyenTienPhong.Models;
using DemoTest_NguyenTienPhong.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DemoTest_NguyenTienPhong.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly FileService _fileService = new FileService();

        // 1. Lấy danh sách (GET)
        [HttpGet]
        public IActionResult GetAll() => Ok(_fileService.ReadUsers());

        // 2. Thêm người dùng (POST)
        [HttpPost]
        public IActionResult Create(User user)
        {
            var users = _fileService.ReadUsers();
            if (users.Any(u => u.Ma == user.Ma)) return BadRequest("Mã đã tồn tại!");

            users.Add(user);
            _fileService.WriteUsers(users);
            return Ok(user);
        }

        // 3. Cập nhật người dùng (PUT)
        [HttpPut("{ma}")]
        public IActionResult Update(string ma, User updatedUser)
        {
            var users = _fileService.ReadUsers();
            var index = users.FindIndex(u => u.Ma == ma);
            if (index == -1) return NotFound();

            users[index] = updatedUser;
            _fileService.WriteUsers(users);
            return Ok(updatedUser);
        }

        // 4. Xóa người dùng (DELETE)
        [HttpDelete("{ma}")]
        public IActionResult Delete(string ma)
        {
            var users = _fileService.ReadUsers();
            var user = users.FirstOrDefault(u => u.Ma == ma);
            if (user == null) return NotFound();

            users.Remove(user);
            _fileService.WriteUsers(users);
            return Ok(new { message = "Đã xóa thành công" });
        }
    }
}
