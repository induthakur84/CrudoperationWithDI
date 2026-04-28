using CrudoperationWithDI.Model;
using CrudoperationWithDI.Services.IServices;
using Microsoft.AspNetCore.Mvc;

namespace CrudoperationWithDI.Controllers
{

    // what is abstraction in programming?
    // it means hiding the implmentation details and showing only the functionality to the user. In this example, we are using the IProductService interface to define the contract for our product service. The ProductController class depends on the IProductService interface, which allows us to achieve abstraction. The controller does not need to know about the implementation details of the ProductService class; it only needs to know about the methods defined in the IProductService interface. This allows us to change the implementation of the ProductService class without affecting the ProductController class, as long as we adhere to the contract defined by the IProductService interface.
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }
        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            //Command and query architecture (CQRS):
            var products = _productService.GetAll();
            return Ok(products);
        }
        [HttpGet("GetById/{id}")]
        public IActionResult GetById(int id)
        {
            var product = _productService.GetById(id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }
        [HttpPost("Add")]
        public IActionResult Add(Product product)
        {
            _productService.Add(product);
            return Ok();
        }
        [HttpPut("Update")]
        public IActionResult Update(Product product)
        {
            _productService.Update(product);
            return Ok();
        }
        [HttpDelete("Delete/{id}")]
        public IActionResult Delete(int id)
        {
            _productService.Delete(id);
            return Ok();

        }
    }
}


//what is dependency injection in c#?

// it means rather than writing alll the code in same controller we can call from outside
