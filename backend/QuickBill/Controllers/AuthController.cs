using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace QuickBill.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<string>> Get()
        {
            return new string[] { "krupal", "bhai" };
        }
    }
}