using ProjetoModeloDDD.Domain.Entities;

namespace ProjetoModeloDDD.Domain.Interfaces.IRepository
{
    // Contrato de repositório com consultas específicas de Cliente
    public interface IClienteRepository : IRepositoryBase<Cliente>
    {
        // Busca clientes pelo nome
        IEnumerable<Cliente> GetByName(string name);
    }
}