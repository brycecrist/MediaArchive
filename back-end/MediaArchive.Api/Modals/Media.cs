class Media
{
    public Guid ID { get; init; }
    public required string Filename { get; init; }
    public required string MediaType { get; init; }
    public long SizeBytes { get; init; }
}