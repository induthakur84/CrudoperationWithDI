using CrudoperationWithDI.Model;
using CrudoperationWithDI.Services.IServices;

namespace CrudoperationWithDI.Services
{

    //Encapsulation:
    // it means wrapping the data and the method in the single units.
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;


        //Constructor
        //injection:
        public ProductService(ApplicationDbContext context)
        {
            _context = context;
        }

        public void Add(Product product)
        {
            _context.Products.Add(product); 
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
           var product = _context.Products.Find(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
            }
        }

        public IEnumerable<Product> GetAll()
        {
            return _context.Products.ToList();
        }

        public Product GetById(int id)
        {
          var product = _context.Products.Find(id);
            return product;
        }



        public void Update(Product product)
        {
          var existingProduct = _context.Products.Find(product.Id);
            if (existingProduct != null)
            {
                existingProduct.Name = product.Name;
                existingProduct.Price = product.Price;
                existingProduct.Description = product.Description;
                _context.SaveChanges();
            }
        }
    }
}
