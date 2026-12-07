namespace MonsterSiren.Uwp.Models;

/// <summary>
/// 表示应用内错误信息的类。
/// </summary>
public record class ErrorInfo
{
    /// <summary>
    /// 错误标题。
    /// </summary>
    public string Title { get; init; }
    /// <summary>
    /// 错误信息。
    /// </summary>
    public string Message { get; init; }
    /// <summary>
    /// 导致错误的异常。
    /// </summary>
    public Exception Exception { get; init; }
}
