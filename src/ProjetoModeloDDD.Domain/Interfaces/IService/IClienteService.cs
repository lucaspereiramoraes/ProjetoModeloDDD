using ProjetoModeloDDD.Domain.Entities;

namespace ProjetoModeloDDD.Domain.Interfaces.IService
{
    // Contrato de serviço com operações específicas de Cliente
    public interface IClienteService : IServiceBase<Cliente>
    {
        // Método específico para obter clientes especiais
        IEnumerable<Cliente> ObterClientesEspeciais(IEnumerable<Cliente> clientes); 
    }
}