using PryTienda.BusinessLogicLayer.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PryTienda.BusinessLogicLayer.Interfaces
{
    public interface ICompanyService
    {
        Task<List<Company>> GetAllCompaniesAsync();
    }
}