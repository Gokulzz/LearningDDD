namespace Ordering.Domain.Abstractions
{
    public interface IEntity<T> : IEntity
    {
        //id can be string or guid or int(any other type)   
        public T Id { get; set; }
    }
    public interface IEntity
    {
        //Audit Fields that will be common for all entities
        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public string? LastModifiedBy { get; set; }
        public DateTime? LastModifiedAt { get; set; }
    }

}
