using ProjetoModeloDDD.Domain.Interfaces.IRepository;
using ProjetoModeloDDD.Domain.Interfaces.IService;
using ProjetoModeloDDD.Domain.Entities;

namespace ProjetoModeloDDD.Domain.Services
{
    // Implementação de serviço específico para Produto, herdando de ServiceBase
    public class ProdutoService : ServiceBase<Produto>, IProdutoService
    {
        private readonly IProdutoRepository _produtoRepository;

        public ProdutoService(IProdutoRepository produtoRepository) : base(produtoRepository)
        {
            _produtoRepository = produtoRepository;
        }

        public IEnumerable<Produto> BuscarPorNome(string nome)
        {
            // Lógica para buscar produtos por nome usando o repositório
            return _produtoRepository.BuscarPorNome(nome);
        }

    }
}