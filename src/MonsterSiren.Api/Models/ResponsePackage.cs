using System.Diagnostics;

namespace MonsterSiren.Api.Models;

/// <summary>
/// 为服务器响应提供通用模型。
/// </summary>
/// <typeparam name="T">响应中数据的类型。</typeparam>
public readonly struct ResponsePackage<T>
{
    /// <summary>
    /// 响应代码。
    /// </summary>
    /// <remarks>
    /// 在特别的情况下，这个属性可能不存在，因此它是可空的。
    /// </remarks>
    public int? Code { get; init; }

    /// <summary>
    /// 响应消息。
    /// </summary>
    [JsonPropertyName("msg")]
    public required string Message { get; init; }

    /// <summary>
    /// 响应中的实际数据。
    /// </summary>
    public T? Data { get; init; }

    /// <summary>
    /// 确定操作是否成功。
    /// </summary>
    /// <returns>若操作成功，则返回 <see langword="true"/>，否则返回 <see langword="false"/>。</returns>
    [DebuggerStepThrough]
    public readonly bool IsSuccess()
    {
        return Code == 0;
    }
}
