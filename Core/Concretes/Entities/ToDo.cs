using Core.Abstacts.Bases;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Concretes.Entities
{
    public class Todo : BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? CompletedDate { get; set; }
        public int CategoryId { get; set; }
        public virtual Category Category{ get; set; }
    }
}
