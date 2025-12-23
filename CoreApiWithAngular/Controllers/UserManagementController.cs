using Microsoft.AspNetCore.Mvc;
using CoreApiWithAngular.Model;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CoreApiWithAngular.Controllers
{
    //[Route("api/[controller]")]
    [Route("UserManagement")]
    [ApiController]
    public class UserManagementController : ControllerBase
    {

        private readonly string _uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "uploads");
        public UserManagementController() 
        {
            if (!Directory.Exists(_uploadDir))
            {
                Directory.CreateDirectory(_uploadDir);
            }
        }

        UserDB dbobj = new UserDB();
        // GET: api/<UserManagementController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<UserManagementController>/5
        [HttpGet]
        [Route("gettabWithId/{id}")]
        public async Task<IActionResult> Get(int id)
        {
            UserCls getEmployee = dbobj.SelectProfileDB(id);
            var fileUrl = Path.Combine(Directory.GetCurrentDirectory(), "uploads", getEmployee.Photo);
            byte[] imageBytes = await System.IO.File.ReadAllBytesAsync(fileUrl);
            string base64String = Convert.ToBase64String(imageBytes);
            getEmployee.Photo = base64String;
            return Ok(getEmployee);
        }

        // POST api/<UserManagementController>
        [HttpPost]
        [Route("inserttab")]
        public async Task<IActionResult> Post([FromForm] UserCreateDTO createdto)
        {
            UserCls userCls = new UserCls();

            if (createdto.Path == null || createdto.Path.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }
            if (!createdto.Path.ContentType.StartsWith("image/"))
            {
                return BadRequest("Only image files are allowed.");
            }
            var filePath = Path.Combine(_uploadDir, createdto.Path.FileName);

            using(var stream=new FileStream(filePath, FileMode.Create))
            {
                await createdto.Path.CopyToAsync(stream);
            }

            userCls.Name = createdto.Name;
            userCls.Age = createdto.Age;
            userCls.Address = createdto.Address;
            userCls.Email=createdto.Email;
            userCls.Photo = createdto.Path.FileName;
            userCls.Username = createdto.Username;
            userCls.Password = createdto.Password;
            dbobj.InsertDB(userCls);

            return await Task.Run(() => Ok(new { message = "Registered Successfully!" }));
        }

        [HttpPost]
        [Route("logintab")]
        public async Task<IActionResult> PostLogin([FromBody] UserLoginDTO createdto)
        {
            UserCls userCls = new UserCls();
            userCls.Username = createdto.Username;
            userCls.Password = createdto.Password;
            string cid = dbobj.LoginDb(userCls);
            if (cid == "1")
            {
                string uid = dbobj.GetUserID(userCls);
                return await Task.Run(() => Ok(new { UserId = uid }));
                //return await Task.Run(() => Ok(new { message = "Success!" }));
            }
            else
            {
                return await Task.Run(() => Ok(new { message = "Invalid Login!" }));

            }
        }

        // PUT api/<UserManagementController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<UserManagementController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
