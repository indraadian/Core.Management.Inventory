namespace Application.Common;

public class AppResult
{
    public bool IsSuccess { get; }
    public string? ErrorMessage { get; }
    public List<string>? Errors { get; }

    protected AppResult(bool isSuccess, string? errorMessage, List<string>? errors)
    {
        IsSuccess = isSuccess;
        ErrorMessage = errorMessage;
        Errors = errors;
    }

    public static AppResult Success() => new AppResult(true, null, null);
    public static AppResult Failure(string errorMessage) => new AppResult(false, errorMessage, null);
    public static AppResult Failure(string errorMessage, List<string> errors)
        => new AppResult(false, errorMessage, errors);
}

public class AppResult<T> : AppResult
{
    public T? Data { get; }

    private AppResult(bool isSuccess, string? errorMessage, List<string>? errors)
        : base(isSuccess, errorMessage, errors)
    {
    }

    private AppResult(bool isSuccess, string? errorMessage, List<string>? errors, T? data)
        : base(isSuccess, errorMessage, errors)
    {
        Data = data;
    }

    public static AppResult<T> Success(T Data) => new AppResult<T>(true, null, null, Data);
    public static AppResult<T> Failure(string errorMessage) => new AppResult<T>(false, errorMessage, null);
    public static AppResult<T> Failure(string errorMessage, List<string> errors)
        => new AppResult<T>(false, errorMessage, errors);
}



//// Abstract record untuk base class, tidak bisa di-instantiate langsung
//public abstract record AppResult2
//{
//    public bool IsSuccess { get; init; }
//    public string? ErrorMessage { get; init; }
//    public IReadOnlyList<string>? Errors { get; init; }

//    // Nested record untuk hasil sukses
//    public sealed record SuccessResult2() : AppResult2
//    {
//        public override bool IsSuccess => true;
//    }

//    // Nested record untuk hasil gagal
//    public sealed record FailureResult2(string ErrorMessage, IReadOnlyList<string>? Errors = null) : AppResult
//    {
//        public override bool IsSuccess => false;
//    }
//}

//// Record generik yang membawa data
//public abstract record AppResult2<T> : AppResult2
//{
//    // Properti untuk menyimpan data
//    public T? Value { get; init; }

//    // Nested record untuk hasil sukses dengan data
//    public sealed record SuccessResult2(T Value) : AppResult2<T>
//    {
//        public override bool IsSuccess => true;
//        public new T Value => Value;
//    }

//    // Nested record untuk hasil gagal dengan error (menggunakan FailureResult dari base class)
//    public new sealed record FailureResult(string ErrorMessage, IReadOnlyList<string>? Errors = null) : AppResult<T>
//    {
//        public override bool IsSuccess => false;
//    }
//}