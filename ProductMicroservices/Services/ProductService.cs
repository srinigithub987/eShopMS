using ProductMicroservices.Services.Interface;
using ProductMicroservices.Model;
using ProductMicroservices.Model.ProductMicroservice.Model;
using ProductMicroservices.Data;

namespace ProductMicroservices.Services
{
    public class ProductService : IProductService
    {
        private readonly DbContextClass _dbContext;
        public ProductService(DbContextClass dbContext)
        {
            _dbContext = dbContext;
        }

        public Product AddProduct(Product product)
        {
            var prod=_dbContext.Products.Add(product);
            _dbContext.SaveChanges();
            return prod.Entity;
        }

        public bool DeleteProduct(int id)
        {
            var filteredData = _dbContext.Products.Where(x => x.ProductId == id).FirstOrDefault();
            var result = _dbContext.Remove(filteredData);
            _dbContext.SaveChanges();
            return result != null ? true : false;
        }

        public Product GetProductById(int id)
        {
            return _dbContext.Products.Where(x => x.ProductId == id).FirstOrDefault();
            // throw new NotImplementedException();
        }

        public IEnumerable<Product> GetProducts()
        {
            return _dbContext.Products.ToList();
        }

        public Product UpdateProduct(Product product)
        {
            var updProd=_dbContext.Products.Update(product);
            _dbContext.SaveChanges();
            return updProd.Entity;
        }
    }
}
