using BPS_API.Models;
using BPS_API.Repository;
using System.Data;

namespace BPS_API.Services
{
    public class ChallanService : IChallanService
    {
        private readonly IChallanRepository _repo;

        public ChallanService(IChallanRepository repo)
        {
            _repo = repo;
        }
        public async Task<List<ChlNatureModel>> GetChallanNature()
        {
            // Business rules go here later
            return await _repo.GetChallanNature();
        }
        public async Task<List<ChlTypeModel>> GetChallanType(int typeid)
        {
            // Business rules go here later
            return await _repo.GetChallanType(typeid);
        }
        public async Task<List<ChlPersonModel>> GetChallanPerson()
        {
            // Business rules go here later
            return await _repo.GetChallanPerson();
        }
        public async Task<List<ChlPrecinctModel>> GetChallanPrecinct()
        {
            // Business rules go here later
            return await _repo.GetChallanPrecinct();
        }
        public async Task<List<ChlBlockModel>> GetChallanBlock(int percent_id)
        {
            // Business rules go here later
            return await _repo.GetChallanBlock(percent_id);
        }
        public async Task<int> InsertChallan(ChlAddModel model)
        {
            // You can add business rules here if needed
            return await _repo.InsertChallan(model);
        }
        public async Task<List<ChlAddModel>> GetTodayChallan(int empid)
        {
            // Business rules go here later
            return await _repo.GetTodayChallan(empid);
        }
        public async Task<int> CheckRegNo(string regNo)
        {
            // Business rules can be added here later
            return await _repo.CheckRegNo(regNo);
        }

    }
}
