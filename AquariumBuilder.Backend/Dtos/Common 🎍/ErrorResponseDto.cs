namespace AquariumBuilder.Backend.Dtos.Common
{
    public class ErrorResponseDto
    {
        public int StatusCode { get; set; } // For example: "404"
        public string Error { get; set; } = string.Empty; // For example: "KeyNotFoundException"
        public string Message { get; set; } = string.Empty; // For example: "Fish not found"
    }
}
