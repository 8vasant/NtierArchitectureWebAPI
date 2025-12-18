namespace WebAPI.DataAccessLayer.Helper
{
    public interface IDbHelper
    {
        Task<List<T>> QueryListAsync<T>(string spName, object parameters =null );
        Task<T> QuerySingleAsync<T>(string spName, object parameters = null);
        Task<T> ExecuteScalarAsync<T>(string spName, object parameters = null);
    }

}