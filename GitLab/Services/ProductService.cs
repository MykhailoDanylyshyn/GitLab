namespace GitLab.Services;

public class ProductService
{
    public string GetAll() => "All products";

    public string GetById(int id) => $"Product {id}";
}