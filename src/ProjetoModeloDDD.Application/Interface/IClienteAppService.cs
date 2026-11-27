using System.Collections.Generic;
using ProjetoModeloDDD.Domain.Entities;

namespace ProjetoModeloDDD.Application.Interface
{
    // Interface de serviço de aplicação para operações específicas de Cliente, estendendo a interface base de serviços de aplicação
    public interface IClienteAppService : IAppServiceBase<Cliente>
    {
        // Método específico para obter clientes especiais
        IEnumerable<Cliente> ObterClientesEspeciais();
    }
}