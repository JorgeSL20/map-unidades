using PryTienda.BusinessLogicLayer.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PryTienda.BusinessLogicLayer.Interfaces
{
    public interface IUnitsService // Cambiado a IUnitsService (plural)
    {
        Task<List<Unit>> GetAllUnitsAsync();
        Task<UnitBatchApiResponse> InsertUnitsBatchAsync(List<UnitBatch> unitsBatch);
    }
}