using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;

namespace myShop.Infurastructure.Repository
{
    public interface IServicesRepository<T> where T : class
    {
        public T GetBy(Expression<Func<T, bool>>? predication=null, string? wordInclude = null, bool asNoTracking = false);
        public List<T> GetAll(Expression<Func<T, bool>>? predication=null, string? wordInclude = null);
        public void Add(T Entity);
        public void AddRange(List<T> Entity);
        public void UpdateTracker(T Entity);
        public void DeleteAlways(T Entites);
        public void DeleteRange(List<T> Entites);
    }
}
