using Godot;

// Дневник остаётся на сцене и после разблокировки доступен для повторного чтения.
public partial class Diary : StaticBody3D, IReadable, ILockable
{
    [Export] public bool IsLocked { get; set; } = true;
    [Export] public string RequiredKeyId { get; set; } = "diary";
    [Export(PropertyHint.MultilineText)] public string Text { get; set; } = "";
    [Export]
    public string TooltipText { get; set; } = "Press E to read diary";

    [Export]
    public string LockedTooltipText { get; set; } = "Diary locked. Find the diary key";

    // Открытый текст запоминает игрок. Он же вызывает Close по E или кнопке.
    public void Interact(Node interactingObject)
    {
        Read(interactingObject);
    }

    public void Read(Node readingObject)
    {
        if (readingObject is not Player player)
            return;

        // Разблокировка нужна только при первом успешном чтении.
        if (!((ILockable)this).TryUnlock(player))
            return;

        player.ShowReadable(this);
    }

    public void Close(Node readingObject)
    {
        if (readingObject is Player player)
        {
            player.CloseReadable(this);
        }
    }
}
