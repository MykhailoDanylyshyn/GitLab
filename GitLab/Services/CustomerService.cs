namespace GitLab.Services;

public class CustomerService
{
    public string GetAll() => "All customers";

    public string GetById(int id) => $"Customer {id}";
}