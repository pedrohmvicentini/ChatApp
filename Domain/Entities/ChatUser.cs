namespace Domain.Entities
{
    public class ChatUser
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }

        protected ChatUser() { }
        public ChatUser(string name)
        {
            Id = Guid.NewGuid();
            Name = name ?? throw new ArgumentNullException(nameof(name));
        }
    }
}
