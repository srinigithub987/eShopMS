using Microsoft.AspNetCore.Mvc;
using ProductMicroservices.Services.Interface;
using ProductMicroservices.Model;
using ProductMicroservices.Model.ProductMicroservice.Model;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ProductMicroservices.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        protected readonly IProductService _productService;
        public ProductsController(IProductService productService)
        {
                _productService = productService;
        }


        // GET: api/<ProductsController>
        [HttpGet]
        public IEnumerable<Product> Get()
        {
          var prods= _productService.GetProducts().ToList();
            return prods;
        }

        // GET api/<ProductsController>/5
        [HttpGet("{id}")]
        public Product Get(int id)
        {
            return _productService.GetProductById(id);
        }

        // POST api/<ProductsController>
        [HttpPost]
        public Product AddProduct(Product product) 
        {
            return _productService.AddProduct(product);
        }

        // PUT api/<ProductsController>/5
        [HttpPut("{id}")]
        public void UpdateProduct(Product product)
        {
            _productService.UpdateProduct(product);

        }

        // DELETE api/<ProductsController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            _productService.DeleteProduct(id);
        }
    }
}
