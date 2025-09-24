using Application.Common;

namespace Application.ErrorTypes;
internal class AppErrorType<T>
{
    public static AppError NotFound = new AppError(nameof(T).ToLowerInvariant(), "not found");
    public static AppError ErrorOccurate = new AppError(nameof(T).ToLowerInvariant(), "one or more error occurate");
}
