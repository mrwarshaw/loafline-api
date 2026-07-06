public record LoafDto(
    Guid id,
    LoafTypeDto loafType, 
    UserDto? recipient = null, 
    DateTime? bakedOn = null, 
    DateTime? deliveredOn = null
);