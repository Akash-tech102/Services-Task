using Microsoft.AspNetCore.Mvc;
using Task_Number_2.Controllers.Services;

namespace Task_Number_2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_productService.GetAll());
        }
        [HttpPost]
        public IActionResult Post(Product product)
        {
            _productService.Add(product);
            return Ok("Product added");
        }
        [HttpPut]
        public IActionResult Put(Product product)
        {
            _productService.Update(product);
            return Ok("Product updated");
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _productService.Delete(id);
            return Ok("Product deleted");
        }


    }



}
