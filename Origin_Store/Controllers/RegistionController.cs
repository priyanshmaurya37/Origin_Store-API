using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Origin_Store.Models;
using BCrypt.Net;
using Origin_Store.Servies;

namespace Origin_Store.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistionController : ControllerBase
    {
        DatabaseConnection con; 
        public RegistionController(DatabaseConnection con)
        {
            this.con = con;
        }


        // New user Registion Data
        [HttpPost]
        public IActionResult UserRegistion([FromForm] Registion data)
        {
            try
            {
                var ExitEmail = con.Registion.FirstOrDefault(x=>x.email ==data.email || x.mobile == data.mobile ); 
                if (ExitEmail != null)
                {
                    return BadRequest("User email ans Mobile allready exit");
                }
                //var ExiteMobile = con.Registion.FirstOrDefault(x => x.mobile == data.mobile);
                //if(ExiteMobile != null)
                //{
                //    return BadRequest("User Mobile Allready exit");
                //}

                // password ko hashe karna ki liye code hai
                string HashePassword = BCrypt.Net.BCrypt.HashPassword(data.password,10);
                data.password = HashePassword;

                con.Registion.Add(data);
                con.SaveChanges();
                return Ok( data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        // All Registion Data show
        [HttpGet]
        public IActionResult showAllData()
        {
            try
            {
                var data = con.Registion.ToList();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //Show Single Registion
        [HttpGet("{id}")]
        public IActionResult singleUser(int id)
        {
            try
            {
                var data = con.Registion.Find(id);
                if(data == null)
                {
                    return NotFound("User Not Found");
                }
                return Ok(data);
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Delete Registion Data User
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            try
            {
                var data = con.Registion.Find(id);
                if(data == null)
                {
                    return NotFound("User not Found");
                }   
                con.Registion.Remove(data);
                con.SaveChanges();
                return Ok("User Delete Successfully");
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Update user in 
        [HttpPut]
        public IActionResult UpdateData([FromForm] Registion data)
        {
            try
            {
                var user = con.Registion.FirstOrDefault(x => x.id == data.id);
                if(user == null)
                {
                    return NotFound("User not Found");
                }
                var hashedpassword = BCrypt.Net.BCrypt.HashPassword(data.password);

                if (data.name != null)
                {
                    user.name = data.name;
                }
                if(data.mobile != null)
                {
                    user.mobile = data.mobile;
                }
                if (data.email != null)
                {
                    user.email = data.email;
                }
                if(data.password != null)
                {
                    user.password = hashedpassword;
                }

                //user.name = data.name;
                //user.mobile = data.mobile;
                //user.email = data.email;
                //user.password = hashedpassword;

                //con.Registion.Update(data);
                con.SaveChanges();
                return Ok("Update Data Successfully");
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }



        // Login Api 
        [HttpPost("Login")]
        public IActionResult LoginUser([FromForm] login data)
        {
            try
            {
                var userdata = con.Registion.FirstOrDefault(x => x.email == data.email);

                if (userdata == null)
                {
                    return NotFound("This email not registerd");
                }

                if (BCrypt.Net.BCrypt.Verify(data.password, userdata.password))
                {
                    ResponseSchema response = new ResponseSchema
                    {
                        Status = "success",
                        Message = "Login Success",
                        Data = data.email
                    };
                    return Ok(response);
                }
                else
                {
                    return NotFound("Email or Password is incorrect");
                }

                return Ok(data.email);
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }

    public class login
    {
        public string email { get; set; }
        public string password { get; set; }
    }
}
