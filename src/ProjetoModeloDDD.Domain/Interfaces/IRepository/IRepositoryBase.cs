namespace ProjetoModeloDDD.Domain.Interfaces.IRepository
{
    // Contrato genérico para operações padrão de repositório (CRUD)
    public interface IRepositoryBase<TEntity> where TEntity : class
    {
        void Add(TEntity obj);          // Insere um registro
        TEntity GetById(int id);        // Busca por chave primária
        IEnumerable<TEntity> GetAll();  // Retorna todos os registros
        void Update(TEntity obj);       // Atualiza um registro
        void Remove(TEntity obj);       // Exclui um registro
        void Dispose();                 // Libera recursos da memória
    }
}