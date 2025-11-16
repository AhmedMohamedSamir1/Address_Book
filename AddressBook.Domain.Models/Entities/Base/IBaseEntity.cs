namespace Address_Book.Domain.Models.Entities.Base
{
    public interface IBaseEntity<TKey> : IEntity
    {
        public TKey Id { get; }
    }
}
