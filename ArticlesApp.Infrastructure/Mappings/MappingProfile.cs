using AutoMapper;
using ArticlesApp.Core.DTOs;
using ArticlesApp.Core.Models;

namespace ArticlesApp.Infrastructure.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Article, ArticleDto>();
        CreateMap<CreateArticleDto, Article>();
        CreateMap<UpdateArticleDto, Article>();

        CreateMap<Product, ProductDto>();
        CreateMap<Rating, RatingDto>();
    }
}
