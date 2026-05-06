namespace MyFirstApi.DTOs
{
    public class LoginResponseDto
    {
        public bool Succeeded { get; set; }
        public string Message { get; set; }
        public IList<string> Roles { get; set; }
    }
}
