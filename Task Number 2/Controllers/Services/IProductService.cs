namespace Task_Number_2.Controllers.Services
{
    public interface IProductService
    {
        List<Product> GetAll();
        Product GetById(int id); 
        void Add(Product product);
        void Update(Product product);
        void Delete(int id);
    }
}
