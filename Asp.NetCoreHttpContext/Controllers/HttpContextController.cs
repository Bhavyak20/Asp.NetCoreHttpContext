using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Asp.NetCoreHttpContext.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HttpContextController: ControllerBase
    {
        [HttpPost]
        [Route("ShowContext/{Id}")]
       // https://localhost:7193/api/HttpContext/ShowContext/1?Age=25&location=Hyd
        public IActionResult Http(int Id ,[FromQuery] int Age, [FromQuery] string location,
            [FromBody] UserDTO user, [FromHeader (Name="Custom-Header")] string CustomHeader)
        {

            //var http = HttpContext;
            //var httpRequestHeader = HttpContext.Request.Headers;
            //var httpRequestBody = HttpContext.Request.Body;
            //var httpRequestPath = HttpContext.Request.Path;


            //HttpContext.Response.Headers.Append("X-Demo-Response", "ThisCameFromServer");
            //HttpContext.Response.Headers.Append("X-Demo-Status", "Success");

            return Ok(new
            {
                RouterID = Id,
                QueryAge = Age,
                QueryLocation = location,
                UserFromBody = user,
                Message = "✅ Data received successfully from client",
            });

            
        }

        [HttpGet("ShowContext/{Id}")]
        public IActionResult GetEmployeeNames(int Id)
        {
            return Ok("Employee fetched successfully");
        }
    }
    public class UserDTO
    {
        public string Name { get; set; }
        public string Email { get; set; }
    }
}
