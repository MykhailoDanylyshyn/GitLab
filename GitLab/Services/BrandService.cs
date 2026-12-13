namespace GitLab.Services;

public class BrandService
{
    public string GetAll() => "All brands";

    public string GetById(int id) => $"Brand {id}";
}