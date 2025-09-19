namespace CommDating.BLL.Services.Interfaces
{
    public interface IService<Key, T>
    {
        //Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(Key key);
        Task<T> RegisterAsync(T entity);
        ////Task<bool> UpdateAsync(T entity);
        //Task<bool> DeleteAsync(Key key);
    }
}
