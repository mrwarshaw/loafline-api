public record UpdateLoafDto(
    Guid id,
    Guid loafTypeId, 
    Guid? recipientId = null, 
    DateTime? bakedOn = null, 
    DateTime? deliveredOn = null
);