public class BaseEntity
{
        public int id{get;set;}
        public DateTime CreatedAt{get;set;} = DateTime.UtcNow;
}