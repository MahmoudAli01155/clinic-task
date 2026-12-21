namespace Clinic.Domain.Common;

public abstract class SoftDeletableEntity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();

    public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;

    public bool IsDeleted { get; private set; }

    public DateTime? DeletedAt { get; private set; }

    public void MarkAsDeleted()
    {
        if (IsDeleted)
        {
            return;
        }

        IsDeleted = true;
        DeletedAt = DateTime.UtcNow;
    }
}
