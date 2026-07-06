public sealed class Loaf : EntityBase
{
    public required LoafType Type { get; set; }
    public User? Recipient { get; set; } = null;
    public DateTime? BakedOn { get; set; } = null;
    public DateTime? DeliveredOn { get; set; } = null;

    private Loaf() {}

    public static Loaf Create(LoafType type, User? recipient = null, DateTime? bakedOn = null, DateTime? deliveredOn = null)
    {
        ValidateInputs(type, recipient, bakedOn, deliveredOn);

        return new Loaf
        {
            Type = type,
            Recipient = recipient,
            BakedOn = bakedOn,
            DeliveredOn = deliveredOn
        };        
    }

    public void Update(LoafType type, User? recipient = null, DateTime? bakedOn = null, DateTime? deliveredOn = null)
    {
        ValidateInputs(type, recipient, bakedOn, deliveredOn);
        Type = type;
        Recipient = recipient;
        BakedOn = bakedOn;
        DeliveredOn = deliveredOn;

        UpdateLastModified();
    }

    private static void ValidateInputs(LoafType type, User? recipient = null, DateTime? bakedOn = null, DateTime? deliveredOn = null)
    {
        
    }
}