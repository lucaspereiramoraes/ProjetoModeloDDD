using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using ProjetoModeloDDD.Domain.Interfaces.IRepository;
using ProjetoModeloDDD.Infra.Data.Context;

namespace ProjetoModeloDDD.Infra.Data.Repositories
{
    // Repositório genérico com as operações básicas de CRUD
    public class RepositoryBase<TEntity> : IDisposable, IRepositoryBase<TEntity> where TEntity : class
    {
        protected readonly ProjetoModeloContext Db;
        protected readonly DbSet<TEntity> DbSet;

        // Injeta o contexto do banco e inicializa o DbSet da entidade
        public RepositoryBase(ProjetoModeloContext context)
        {
            Db = context;
            DbSet = Db.Set<TEntity>();
        }

        // Insere um novo registro
        public virtual void Add(TEntity obj)
        {
            DbSet.Add(obj);
            SaveChanges();
        }

        // Busca um registro pela chave primária (Id)
        public virtual TEntity GetById(int id)
        {
            return DbSet.Find(id);
        }

        // Retorna todos os registros da tabela
        public virtual IEnumerable<TEntity> GetAll()
        {
            return DbSet.ToList();
        }

        // Marca o registro como modificado e atualiza no banco
        public virtual void Update(TEntity obj)
        {
            Db.Entry(obj).State = EntityState.Modified;
            SaveChanges();
        }

        // Exclui o registro do banco
        public virtual void Remove(TEntity obj)
        {
            DbSet.Remove(obj);
            SaveChanges();
        }

        // Libera os recursos do contexto na memória
        public void Dispose()
        {
            Db.Dispose();
            GC.SuppressFinalize(this);
        }

        // Efetiva as alterações no banco de dados
        private void SaveChanges()
        {
            Db.SaveChanges();
        }
    }
}