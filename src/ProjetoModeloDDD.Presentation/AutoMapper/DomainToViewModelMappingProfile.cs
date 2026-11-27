using AutoMapper;
using ProjetoModeloDDD.Domain.Entities;
using ProjetoModeloDDD.Presentation.ViewModels;

namespace ProjetoModeloDDD.Presentation.AutoMapper;

// Mapeia entidades do Domínio para ViewModels de exibição
public class DomainToViewModelMappingProfile : Profile
{
    public DomainToViewModelMappingProfile()
    {
        CreateMap<Cliente, ClienteViewModel>();
        CreateMap<Produto, ProdutoViewModel>();
    }
}
