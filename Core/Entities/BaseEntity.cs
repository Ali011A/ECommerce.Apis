using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Entities
{
    public class BaseEntity
    {
        public int Id { get; set; }
        // This property is used to track the creation date of the entity.
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        // This property is used to track the last modification date of the entity.
        public DateTime? UpdatedAt { get; set; }
        // This property can be used for soft deletion.
        public bool IsDeleted { get; set; } = false;    
    }
}
