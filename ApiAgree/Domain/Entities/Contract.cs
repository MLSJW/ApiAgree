namespace ApiAgree.Domain.Entities
{
    internal class Contract
    {
        int Id { get; set; }
        string? Title { get; set; }
        string? Method { get; set; }
        string? Path { get; set; }
        string? RequestJson { get; set; }
        string? ResponseJson { get; set; }
        int? Version { get; set; }
    }
}
