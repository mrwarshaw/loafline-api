public record CreateLoafDto(
    Guid loafTypeId, 
    Guid? recipientId = null, 
    DateTime? bakedOn = null, 
    DateTime? deliveredOn = null
);