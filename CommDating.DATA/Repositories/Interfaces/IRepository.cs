namespace CommDating.DATA.Repositories.Interfaces
{
    // Repository generico con i metodi comuni a tutte le entities/repository
    // Implementeremo questi metodi nei repository specifici per ogni entità
    // I metodi propri ad una entità specifica saranno implementati nei repository specifici
    public interface IRepository<Key, T>
    {
        //Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(Key key);
        //Task<IEnumerable<T>> GetByIdsAsync(List<Key> keys);
        Task<T> RegisterAsync(T entity);
        //Task<bool> UpdateAsync(T entity);
        //Task<bool> DeleteAsync(Key key);
    }
}
