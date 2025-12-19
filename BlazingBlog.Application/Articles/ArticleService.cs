using BlazingBlog.Domain.Articles;

namespace BlazingBlog.Application.Articles;
// replaced with Mediator and CQRS
public class ArticleService : IArticleService
{
    private readonly IArticleRepository _articleRepository;

    public ArticleService(IArticleRepository articleRepository)
    {
        _articleRepository = articleRepository;
    }

    public async Task<List<Article>> GetAllArticlesAsync()
    {
        return await _articleRepository.GetAllArticlesAsync();
    }
    /* public List<Article> GetAllArticles()
    {
        return new List<Article> {
           new Article
            {
                Id = 1,
                Title = "My first article",
                Content = "This is my first article"
           },
            new Article
            {
                Id = 2,
                Title = "My second article",
                Content = "This is my second article"
            },
        };
     } */
}