using ProjetoModeloDDD.Domain.Entities;
using ProjetoModeloDDD.Domain.Interfaces.IRepository;
using ProjetoModeloDDD.Domain.Interfaces.IService;

namespace ProjetoModeloDDD.Domain.Services
{
    // Implementação de serviço específico para Cliente, herdando de ServiceBase
    public class ClienteService : ServiceBase<Cliente>, IClienteService
    {
        private readonly IClienteRepository _clienteRepository;

        public ClienteService(IClienteRepository clienteRepository) : base(clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }

        // Filtra os clientes aplicando a regra de negócio da entidade Cliente
        public IEnumerable<Cliente> ObterClientesEspeciais(IEnumerable<Cliente> clientes)
        {
            return clientes.Where(c => c.ClienteEspecial(c));
        }
    }
}