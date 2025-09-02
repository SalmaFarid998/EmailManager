namespace Chatter.Domain.Domains
{
    public class EmailMessage
    {
        public Guid Id { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public string? InReplyTo { get; set; }
        public string? References { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public DateTime SentAt { get; set; }
        public Guid ConverstaionId { get; set; }

    }
}
