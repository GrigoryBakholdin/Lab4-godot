using Godot;

// Книга, которую игрок может прочитать.
public partial class Book : StaticBody3D, IReadable
{
    [Export]
    public string TooltipText { get; set; } = "Press E to read";

    [Export(PropertyHint.MultilineText)]
    public string Text { get; set; }

    // Открытый текст запоминает игрок. Он же вызывает Close по E или кнопке.
    public void Interact(Node interactingObject)
    {
        Read(interactingObject);
    }

    public void Read(Node readingObject)
    {
        if (readingObject is Player player)
        {
            player.ShowReadable(this);
        }
    }

    // Закрытие интерфейса чтения.
    public void Close(Node readingObject)
    {
        if (readingObject is Player player)
        {
            player.CloseReadable(this);
        }
    }
}
