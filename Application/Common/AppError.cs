using System.Runtime.CompilerServices;

namespace Application.Common;
public class AppError
{
    public string Code { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;

    public AppError(string code, string message)
    {
        this.Code = code;
        this.Message = message;
    }

    public static implicit operator AppResult(AppError error) => new AppError(error.Code, error.Message);
}
