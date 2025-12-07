using Core.Abstracts.IServices;
using DAL.Contexts;

namespace DAL
{
    public class UnitOfWorkFactory
    {
        // Factory Design Pattern
        // Lazy Loading
        public static IUnitOfWork Create()
        {
            var context = new TodoDb();
            return new UnitOfWork(context);
        }
    }
}
