namespace GitLab.Services;

public class OrderService
{
    public string GetAll() => "All orders";

    public string GetById(int id) => $"Order {id}";
}