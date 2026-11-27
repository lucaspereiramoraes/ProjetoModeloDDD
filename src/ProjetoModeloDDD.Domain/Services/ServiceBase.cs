using ProjetoModeloDDD.Domain.Interfaces.IRepository;
using ProjetoModeloDDD.Domain.Interfaces.IService;

namespace ProjetoModeloDDD.Domain.Services
{
    // Implementação de serviço base genérico para operações CRUD
    public class ServiceBase<TEntity> : IDisposable, IServiceBase<TEntity> where TEntity : class
    {
        private readonly IRepositoryBase<TEntity> _repository;

        public ServiceBase(IRepositoryBase<TEntity> repository)
        {
            _repository = repository;
        }

        // Implementação de métodos genéricos para operações CRUD
        public void Add(TEntity obj)
        {
            // Lógica para adicionar a entidade
            _repository.Add(obj);
        }

        public TEntity GetById(int id)
        {
            // Lógica para obter a entidade por ID
            return _repository.GetById(id);
        }

        public IEnumerable<TEntity> GetAll()
        {
            // Lógica para obter todas as entidades
            return _repository.GetAll();
        }

        public void Update(TEntity obj)
        {
            // Lógica para atualizar a entidade
            _repository.Update(obj);
        }

        public void Remove(TEntity obj)
        {
            // Lógica para remover a entidade
            _repository.Remove(obj);
        }

        public void Dispose()
        {
            // Lógica para liberar recursos, se necessário
            _repository.Dispose();
        }
    }
}