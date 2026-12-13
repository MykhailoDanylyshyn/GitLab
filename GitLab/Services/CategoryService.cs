namespace GitLab.Services;

public class CategoryService
{
    public string GetAll() => "All categories";

    public string GetById(int id) => $"Category {id}";
}