namespace GitLab.Services;

public class ReviewService
{
    public string GetAll() => "All reviews";

    public string GetById(int id) => $"Review {id}";
}