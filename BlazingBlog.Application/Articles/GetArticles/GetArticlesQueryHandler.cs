using BlazingBlog.Domain.Articles;
using Mapster;
using MediatR;

namespace BlazingBlog.Application.Articles.GetArticles;
// assembly scan inside the DI specifies that all IRequestHandler implementations are registered
public class GetArticlesQueryHandler : IRequestHandler<GetArticlesQuery, List<ArticleResponse>> // List<Article>
{
    private readonly IArticleRepository _articleRepository;

    public GetArticlesQueryHandler(IArticleRepository articleRepository)
    {
        _articleRepository = articleRepository;
    }

    // Task<List<Article>>
    public async Task<List<ArticleResponse>> Handle(GetArticlesQuery request, CancellationToken cancellationToken)
    {
        var articles = await _articleRepository.GetAllArticlesAsync();
        return articles.Adapt<List<ArticleResponse>>();
    }
}
