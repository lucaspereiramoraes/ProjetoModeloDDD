using AutoMapper;
using ProjetoModeloDDD.Domain.Entities;
using ProjetoModeloDDD.Presentation.ViewModels;

namespace ProjetoModeloDDD.Presentation.AutoMapper;

// Mapeia ViewModels recebidas das telas para entidades do Domínio
public class ViewModelToDomainMappingProfile : Profile
{
    public ViewModelToDomainMappingProfile()
    {
        CreateMap<ClienteViewModel, Cliente>();
        CreateMap<ProdutoViewModel, Produto>();
    }
}
