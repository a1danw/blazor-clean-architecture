using BlazingBlog.Domain.Articles;
using Mapster;
using MediatR;

namespace BlazingBlog.Application.Articles.UpdateArticle;

public class UpdateArticleCommandHandler : IRequestHandler<UpdateArticleCommand, ArticleResponse?>
{
    private readonly IArticleRepository _articleRepository;

    public UpdateArticleCommandHandler(IArticleRepository articleRepository)
    {
        _articleRepository = articleRepository;
    }

    public async Task<ArticleResponse?> Handle(UpdateArticleCommand request, CancellationToken cancellationToken)
    {
        var updateArticle = request.Adapt<Article>();
        var article = await _articleRepository.UpdateArticleAsync(updateArticle);
        if (article is null) return null;

        return article.Adapt<ArticleResponse>();
    }
}
