using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace NguyenNgoKhanhDuy_DH52200571.Services;

public sealed class EmailService : IEmailService
{
    private readonly EmailSettings _settings;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IOptions<EmailSettings> options, ILogger<EmailService> logger)
    {
        _settings = options.Value;
        _logger = logger;
    }

    public async Task SendAsync(string to, string subject, string htmlBody, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(to)) return;
        if (string.IsNullOrWhiteSpace(_settings.Host)
            || string.IsNullOrWhiteSpace(_settings.From)
            || string.IsNullOrWhiteSpace(_settings.UserName)
            || string.IsNullOrWhiteSpace(_settings.Password))
            throw new InvalidOperationException("Chưa cấu hình đầy đủ SMTP trong User Secrets.");

        var password = _settings.Password.Replace(" ", string.Empty);

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_settings.FromName, _settings.From));
        message.To.Add(MailboxAddress.Parse(to));
        message.Subject = subject;
        message.Body = new BodyBuilder { HtmlBody = htmlBody }.ToMessageBody();

        var security = _settings.EnableSsl
            ? (_settings.Port == 465 ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTls)
            : SecureSocketOptions.None;

        using var client = new SmtpClient { Timeout = 20000 };
        try
        {
            await client.ConnectAsync(_settings.Host, _settings.Port, security, cancellationToken);
            client.AuthenticationMechanisms.Remove("XOAUTH2");
            await client.AuthenticateAsync(_settings.UserName, password, cancellationToken);
            await client.SendAsync(message, cancellationToken);
            await client.DisconnectAsync(true, cancellationToken);
        }
        catch (AuthenticationException ex) when (_settings.Host.Contains("gmail", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogError(ex, "Gmail từ chối xác thực SMTP cho {Email}", _settings.UserName);
            throw new InvalidOperationException(
                "Gmail từ chối đăng nhập SMTP. Hãy bật xác minh 2 bước và dùng Mật khẩu ứng dụng 16 ký tự, không dùng mật khẩu Gmail thông thường.", ex);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Không thể gửi email đến {Email}", to);
            throw;
        }
    }
}