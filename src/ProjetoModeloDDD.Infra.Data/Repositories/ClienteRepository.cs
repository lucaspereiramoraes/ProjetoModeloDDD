using System.Collections.Generic;
using System.Linq;
using ProjetoModeloDDD.Domain.Entities;
using ProjetoModeloDDD.Domain.Interfaces.IRepository;
using ProjetoModeloDDD.Infra.Data.Context;

namespace ProjetoModeloDDD.Infra.Data.Repositories
{
    // Repositório específico para operações da entidade Cliente
    public class ClienteRepository : RepositoryBase<Cliente>, IClienteRepository
    {
        // Repassa o contexto do banco para o RepositoryBase
        public ClienteRepository(ProjetoModeloContext context) : base(context)
        {
        }

        // Busca clientes filtrando pelo nome
        public IEnumerable<Cliente> GetByName(string name)
        {
            return Db.Clientes.Where(c => c.Nome == name).ToList();
        }
    }
}