namespace NguyenNgoKhanhDuy_DH52200571.Services;

public sealed class EmailSettings
{
    public string Host { get; set; } = "";
    public int Port { get; set; } = 587;
    public string UserName { get; set; } = "";
    public string Password { get; set; } = "";
    public string From { get; set; } = "";
    public string FromName { get; set; } = "Trung tâm bóng r?";
    public bool EnableSsl { get; set; } = true;
}
