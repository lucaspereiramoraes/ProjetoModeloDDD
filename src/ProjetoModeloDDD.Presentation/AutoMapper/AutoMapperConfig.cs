using Microsoft.Extensions.DependencyInjection;

namespace ProjetoModeloDDD.Presentation.AutoMapper;

// Registra os perfis do AutoMapper na injeção de dependência
public static class AutoMapperConfig
{
    public static void RegisterMapping(this IServiceCollection services)
    {
        services.AddAutoMapper(cfg => { },
            typeof(DomainToViewModelMappingProfile),
            typeof(ViewModelToDomainMappingProfile));
    }
}