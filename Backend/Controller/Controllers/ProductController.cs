/* Objects/Domain <-->  Repository/DataAccess Layer <--> Services/Business Layer <--> Controller/Presentation Layer */
//                                                                                   /*----------------------------*/                       

//Presentation Layer : Client Interface (Web API)

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Backend_ArtMarketplace.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
    }
}
