using MediatR;

namespace BlazingBlog.Application.Articles.GetArticles;
// read operation query request, mediatr finds the matching handler
public class GetArticlesQuery : IRequest<List<ArticleResponse>> // <List<Article>>
{
}
