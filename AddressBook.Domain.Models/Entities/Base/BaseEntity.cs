using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Address_Book.Domain.Models.Entities.Base
{
    public class BaseEntity<TKey> : IBaseEntity<TKey>
    {
        [Key, Required, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public TKey Id { get; set; }
    }
}
