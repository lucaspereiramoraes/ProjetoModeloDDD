using ProjetoModeloDDD.Application.Interface;
using ProjetoModeloDDD.Domain.Interfaces.IService;

namespace ProjetoModeloDDD.Application
{
    // Classe base de serviço de aplicação genérica (ponte entre Presentation e Domain)
    public class AppServiceBase<TEntity> : IDisposable, IAppServiceBase<TEntity> where TEntity : class
    {
        private readonly IServiceBase<TEntity> _serviceBase;

        // Injeta o serviço de domínio genérico
        public AppServiceBase(IServiceBase<TEntity> serviceBase)
        {
            _serviceBase = serviceBase;
        }

        // Encaminha inserção para o serviço de domínio
        public void Add(TEntity obj)
        {
            _serviceBase.Add(obj);
        }

        // Encaminha busca de todos os registros
        public IEnumerable<TEntity> GetAll()
        {
            return _serviceBase.GetAll();
        }

        // Encaminha busca por chave primária (Id)
        public TEntity GetById(int id)
        {
            return _serviceBase.GetById(id);
        }

        // Encaminha atualização do registro
        public void Update(TEntity obj)
        {
            _serviceBase.Update(obj);
        }

        // Encaminha remoção do registro
        public void Remove(TEntity obj)
        {
            _serviceBase.Remove(obj);
        }

        // Libera recursos do serviço de domínio
        public void Dispose()
        {
            _serviceBase.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}