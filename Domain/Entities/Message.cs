using Domain.ValueObjects;

namespace Domain.Entities
{
    public class Message
    {
        public Guid Id { get; private set; }
        public Guid SenderId { get; private set; }
        public string SenderName { get; private set; }
        public MessageContent Content { get; private set; }
        public DateTimeOffset SentAt { get; private set; }

        protected Message() { }

        public Message(Guid senderId, string senderName, MessageContent content)
        {
            Id = Guid.NewGuid();
            SenderId = senderId;
            SenderName = senderName;
            Content = content ?? throw new ArgumentNullException(nameof(content));
            SentAt = DateTimeOffset.UtcNow;
        }
    }
}
