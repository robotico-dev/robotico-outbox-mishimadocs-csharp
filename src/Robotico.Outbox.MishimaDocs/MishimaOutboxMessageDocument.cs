namespace Robotico.Outbox.MishimaDocs;

/// <summary>
/// Wire shape for one outbox row stored as a Mishima JSON document.
/// </summary>
internal sealed class MishimaDocsOutboxMessageDocument
{
    public string Id { get; set; } = "";

    public string MessageType { get; set; } = "";

    public string Payload { get; set; } = "";

    public DateTime CreatedAtUtc { get; set; }
}
