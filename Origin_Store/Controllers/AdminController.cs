using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Origin_Store.Models;
using Origin_Store.Servies;

namespace Origin_Store.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize(Roles = "Admin")]
    //[AllowAnonymous]
    public class AdminController : ControllerBase
    {
        DatabaseConnection connection;
        public AdminController(DatabaseConnection connection)
        {
            this.connection = connection;
        }

        [HttpPost]
        public IActionResult CreateAdmin([FromForm] Admin data)
        {
            try
            {
                var isExist = connection.Admin.FirstOrDefault(x => x.email == data.email);
                if (isExist != null)
                {
                    return BadRequest("User with this Email Allready Registered");
                }
                connection.Admin.Add(data);
                connection.SaveChanges();
                return Ok("Admin created successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        // show all admin
        [HttpGet]
        public IActionResult ShowAllAdmin()
        {
            try
            {
                var data = connection.Admin.ToList();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);


            }
        }

        // show single admin
        [HttpGet("{id}")]
        public IActionResult SingleAdmin(int id)
        {
            try
            {
                var data = connection.Admin.Find(id);
                if(data == null)
                {
                    return NotFound("User not Found");
                }
                return Ok(data);
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Delete Admin
        [HttpDelete("{id}")]
        public IActionResult DeleteAdmin(int id)
        {
            try
            {
                var data = connection.Admin.Find(id);

                if(data == null)
                {
                    return NotFound("User Not Found");
                }

                connection.Admin.Remove(data);
                connection.SaveChanges();
                return Ok("Data Deleted Successfully");
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Update Admin Data
        [HttpPut]
        public IActionResult UpdateAdmin([FromForm] Admin data)
        {
            try
            {
                connection.Admin.Update(data);
                connection.SaveChanges();
                return Ok("Update Data successfullay");
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Change Admin Password
        [HttpPatch]

        public IActionResult ChangePassword([FromForm] ChangePassword data)
        {
            try
            {
                var olddata = connection.Admin.FirstOrDefault(x => x.id == data.id && x.password == data.oldpassword);
                if(olddata == null)
                {
                    return NotFound("Old Password Did not Match");
                }
                olddata.password = data.newpassword;
                connection.Admin.Update(olddata);
                connection.SaveChanges();
                return Ok("Password Change Successfully");
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // login admin
        [HttpPost("Login")]
        public IActionResult LoginUser([FromForm] Login data)
        {
            try
            {
                var userdata = connection.Admin.FirstOrDefault(x => x.email == data.email && x.password == data.password);
                if(userdata != null)
                {
                    return Ok(data.email);
                }
                else
                {
                    return NotFound("email & password incorrect");
                }

                
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }

    public class ChangePassword
    {
        public int id { get; set; }
        public string oldpassword { get; set; }
        public string newpassword { get; set; }
    }


    public class Login
    {
        public string email { get; set; } = string.Empty;
        public string password { get; set; } = string.Empty;
    }
}
