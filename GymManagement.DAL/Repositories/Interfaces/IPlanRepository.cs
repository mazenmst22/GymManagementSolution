using GymManagement.Models;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.DAL.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(bool tracking = false, CancellationToken ct=default);
        Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> AddAsync(Plan _plan, CancellationToken ct = default);
        Task<int> UpdateAsync(Plan _plan, CancellationToken ct = default);
        Task<int> DeleteAsync(Plan _plan, CancellationToken ct = default);

    }
}
