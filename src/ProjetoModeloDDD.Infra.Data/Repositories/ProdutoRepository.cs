using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using ProjetoModeloDDD.Domain.Entities;
using ProjetoModeloDDD.Domain.Interfaces.IRepository;
using ProjetoModeloDDD.Infra.Data.Context;

namespace ProjetoModeloDDD.Infra.Data.Repositories
{
    // Repositório específico para operações da entidade Produto
    public class ProdutoRepository : RepositoryBase<Produto>, IProdutoRepository
    {
        // Repassa o contexto do banco para o RepositoryBase
        public ProdutoRepository(ProjetoModeloContext context) : base(context)
        {
        }

        // Sobrescreve GetAll para incluir os dados do Cliente relacionado
        public override IEnumerable<Produto> GetAll()
        {
            return Db.Produtos.AsNoTracking().Include(p => p.Cliente).ToList();
        }

        // Sobrescreve GetById para incluir os dados do Cliente relacionado
        public override Produto GetById(int id)
        {
            return Db.Produtos.AsNoTracking().Include(p => p.Cliente).FirstOrDefault(p => p.ProdutoId == id);
        }

        // Busca produtos filtrando pelo nome
        public IEnumerable<Produto> BuscarPorNome(string nome)
        {
            return Db.Produtos.AsNoTracking().Include(p => p.Cliente).Where(p => p.Nome == nome).ToList();
        }
    }
}