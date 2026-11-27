using ProjetoModeloDDD.Domain.Entities;

namespace ProjetoModeloDDD.Application.Interface
{
    // Interface de serviço de aplicação para Produto, estendendo a interface base
    public interface IProdutoAppService : IAppServiceBase<Produto>
    {
        // Método específico para buscar produtos por nome, além das operações CRUD genéricas definidas na interface base
        IEnumerable<Produto> BuscarPorNome(string nome);
    }
}