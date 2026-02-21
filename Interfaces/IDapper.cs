using Dapper;
using System.Data.Common;
using System.Data;

namespace OrganicFoodSupply.Interfaces
{
    public interface IDapper : IDisposable
    {
      
        Task<T> Get<T>(string sp, DynamicParameters parms, CommandType commandType = CommandType.StoredProcedure);
        Task<List<T>> GetAll<T>(string sp, DynamicParameters parms, CommandType commandType = CommandType.StoredProcedure);
    }
}
