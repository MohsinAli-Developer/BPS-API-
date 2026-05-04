using BPS_API.Models;
using System.Data;

namespace BPS_API.Repository
{
    public interface IChallanRepository
    {
        Task<List<ChlNatureModel>> GetChallanNature();
        Task<List<ChlTypeModel>> GetChallanType(int typeid);
        Task<List<ChlPersonModel>> GetChallanPerson();
        Task<List<ChlPrecinctModel>> GetChallanPrecinct();
        Task<List<ChlBlockModel>> GetChallanBlock(int percent_id);
        Task<int> InsertChallan(ChlAddModel model);
        Task<List<ChlAddModel>> GetTodayChallan(int empid);
        Task<int> CheckRegNo(string regNo);
    }
}
