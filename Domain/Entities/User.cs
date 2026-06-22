using API__CONSTRUTORA.Domain.Interfaces;

namespace API__CONSTRUTORA.Domain.Entities
{
    public class User:IData
    {
        public Identifier Id { get; set; } = null!;

        IIdentifier IData.Identifier => Id;

        public DateTimeOffset CreatedAt { get; set; }

        public string Name { get; set; } = string.Empty;



    }
}
