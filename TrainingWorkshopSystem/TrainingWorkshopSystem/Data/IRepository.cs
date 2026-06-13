using System.Collections.Generic;

namespace TrainingWorkshopSystem.Data
{
    /// <summary>
    /// Generic repository interface — demonstrates interface usage
    /// across multiple data-access classes (Learner, Workshop, Session, Enrolment).
    /// </summary>
    public interface IRepository<T>
    {
        List<T> GetAll();
        T GetById(int id);
        int Add(T entity);
        void Update(T entity);
        void Delete(int id);
    }
}
