using API__CONSTRUTORA.Domain.Models;

namespace API__CONSTRUTORA.Domain.Interfaces
{
    /// <summary>
    /// Representa uma interface de dados que pode ser usada para armazenar informações relacionadas a um determinado contexto.
    /// </summary>
    public interface IData
    {
        IIdentifier Identifier { get; }

        DateTimeOffset CreatedAt { get; }
    }
}
