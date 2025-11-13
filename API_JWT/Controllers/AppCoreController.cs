using API_JWT.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace API_JWT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppCoreController : ControllerBase
    {
        private Context _context;
        private IConfiguration _config;
        protected IConfiguration Configuration => _config ??= HttpContext.RequestServices.GetService<IConfiguration>();
        protected Context Context => _context ??=HttpContext.RequestServices.GetService<Context>();
    }
}
