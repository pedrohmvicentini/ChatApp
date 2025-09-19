namespace Domain.ValueObjects
{
    public class MessageContent
    {
        public string Text { get; }

        public MessageContent(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Message cannot be empty", nameof(text));
            if (text.Length > 2000)
                throw new ArgumentException("Message too long", nameof(text));

            Text = text;
        }

        public override string ToString() => Text;
    }
}
