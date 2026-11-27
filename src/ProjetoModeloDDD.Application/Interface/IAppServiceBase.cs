namespace ProjetoModeloDDD.Application.Interface
{
    // Interface base para serviços de aplicação, definindo operações CRUD genéricas
    public interface IAppServiceBase<TEntity> where TEntity : class
    {
        void Add(TEntity obj);
        TEntity GetById(int id);
        IEnumerable<TEntity> GetAll();
        void Update(TEntity obj);
        void Remove(TEntity obj);
    }
}