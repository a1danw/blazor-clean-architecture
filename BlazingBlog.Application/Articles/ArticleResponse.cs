namespace BlazingBlog.Application.Articles;
// DTO response
public record struct ArticleResponse(
    int Id,
    string Title,
    string? Content,
    DateTime DatePublished,
    bool IsPublished)
{
}
