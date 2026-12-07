using MonsterSiren.Api.Helpers;
using MonsterSiren.Api.Models.Album;
using MonsterSiren.Api.Models.News;
using System.Net;

namespace MonsterSiren.Api.Services;

/// <summary>
/// 塞壬唱片搜索服务。
/// </summary>
public static class SearchService
{
    /// <summary>
    /// 搜索专辑及新闻信息。
    /// </summary>
    /// <param name="keyword">搜索关键字。</param>
    /// <returns>包含专辑及新闻信息的 <see cref="SearchAlbumAndNewsResult"/>。若结果较多，各分类将只返回前十项。</returns>
    /// <exception cref="ArgumentNullException"><paramref name="keyword"/> 为 <see langword="null"/> 或空白。</exception>
    /// <exception cref="ArgumentOutOfRangeException">参数错误。</exception>
    /// <exception cref="HttpRequestException">由于网络问题，操作失败。</exception>
    public static async Task<SearchAlbumAndNewsResult> SearchAlbumAndNewsAsync(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            throw new ArgumentNullException(nameof(keyword), "搜索关键字不能为 null 或空白。");
        }

        Stream jsonStream = await HttpClientProvider.HttpClient.GetStreamAsync($"search?keyword={WebUtility.UrlEncode(keyword)}");
        ResponsePackage<SearchAlbumAndNewsResult> result = await JsonSerializer.DeserializeAsync(jsonStream, MsrSerializerContext.Default.ResponsePackageSearchAlbumAndNewsResult);

        if (result.IsSuccess())
        {
            return result.Data;
        }
        else
        {
            throw new ArgumentOutOfRangeException($"传入参数错误\n错误代码：{result.Code}\n错误信息：{result.Message}");
        }
    }

    /// <summary>
    /// 搜索专辑信息。
    /// </summary>
    /// <param name="keyword">搜索关键字。</param>
    /// <returns>包含专辑信息的 <see cref="ListPackage{T}"/>。若结果较多，将只返回前十项。</returns>
    /// <exception cref="ArgumentNullException"><paramref name="keyword"/> 为 <see langword="null"/> 或空白。</exception>
    /// <exception cref="ArgumentOutOfRangeException">参数错误。</exception>
    /// <exception cref="HttpRequestException">由于网络问题，操作失败。</exception>
    public static async Task<ListPackage<AlbumInfo>> SearchAlbumAsync(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            throw new ArgumentNullException(nameof(keyword), "搜索关键字不能为 null 或空白。");
        }

        Stream jsonStream = await HttpClientProvider.HttpClient.GetStreamAsync($"search/album?keyword={WebUtility.UrlEncode(keyword)}");
        ResponsePackage<ListPackage<AlbumInfo>> result = await JsonSerializer.DeserializeAsync(jsonStream, MsrSerializerContext.Default.ResponsePackageListPackageAlbumInfo);

        if (result.IsSuccess())
        {
            return result.Data;
        }
        else
        {
            throw new ArgumentOutOfRangeException($"传入参数错误\n错误代码：{result.Code}\n错误信息：{result.Message}");
        }
    }

    /// <summary>
    /// 搜索专辑信息。
    /// </summary>
    /// <param name="keyword">搜索关键字。</param>
    /// <param name="lastCid">上次请求中，列表最后一项的 CID。</param>
    /// <returns>包含专辑信息的 <see cref="ListPackage{T}"/>。若结果较多，将只返回前十项。</returns>
    /// <exception cref="ArgumentNullException"><paramref name="keyword"/> 或 <paramref name="lastCid"/> 为 <see langword="null"/> 或空白。</exception>
    /// <exception cref="ArgumentOutOfRangeException">参数错误。</exception>
    /// <exception cref="HttpRequestException">由于网络问题，操作失败。</exception>
    public static async Task<ListPackage<AlbumInfo>> SearchAlbumAsync(string keyword, string lastCid)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            throw new ArgumentNullException(nameof(keyword), "搜索关键字不能为 null 或空白。");
        }

        if (string.IsNullOrWhiteSpace(lastCid))
        {
            throw new ArgumentNullException(nameof(lastCid), $"“{nameof(lastCid)}”不能为 null 或空白。");
        }

        Stream jsonStream = await HttpClientProvider.HttpClient.GetStreamAsync($"search/album?keyword={WebUtility.UrlEncode(keyword)}&lastCid={lastCid}");
        ResponsePackage<ListPackage<AlbumInfo>> result = await JsonSerializer.DeserializeAsync(jsonStream, MsrSerializerContext.Default.ResponsePackageListPackageAlbumInfo);

        if (result.IsSuccess())
        {
            return result.Data;
        }
        else
        {
            throw new ArgumentOutOfRangeException($"传入参数错误\n错误代码：{result.Code}\n错误信息：{result.Message}");
        }
    }

    /// <summary>
    /// 搜索新闻信息。
    /// </summary>
    /// <param name="keyword">搜索关键字。</param>
    /// <returns>包含新闻信息的 <see cref="ListPackage{T}"/>。若结果较多，将只返回前十项。</returns>
    /// <exception cref="ArgumentNullException"><paramref name="keyword"/> 为 <see langword="null"/> 或空白。</exception>
    /// <exception cref="ArgumentOutOfRangeException">参数错误。</exception>
    /// <exception cref="HttpRequestException">由于网络问题，操作失败。</exception>
    public static async Task<ListPackage<NewsInfo>> SearchNewsAsync(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            throw new ArgumentNullException(nameof(keyword), "搜索关键字不能为 null 或空白。");
        }

        Stream jsonStream = await HttpClientProvider.HttpClient.GetStreamAsync($"search/news?keyword={WebUtility.UrlEncode(keyword)}");
        ResponsePackage<ListPackage<NewsInfo>> result = await JsonSerializer.DeserializeAsync(jsonStream, MsrSerializerContext.Default.ResponsePackageListPackageNewsInfo);

        if (result.IsSuccess())
        {
            return result.Data;
        }
        else
        {
            throw new ArgumentOutOfRangeException($"传入参数错误\n错误代码：{result.Code}\n错误信息：{result.Message}");
        }
    }

    /// <summary>
    /// 搜索新闻信息。
    /// </summary>
    /// <param name="keyword">搜索关键字。</param>
    /// <param name="lastCid">上次请求中，列表最后一项的 CID。</param>
    /// <returns>包含新闻信息的 <see cref="ListPackage{T}"/>。若结果较多，将只返回前十项。</returns>
    /// <exception cref="ArgumentNullException"><paramref name="keyword"/> 或 <paramref name="lastCid"/> 为 <see langword="null"/> 或空白。</exception>
    /// <exception cref="ArgumentOutOfRangeException">参数错误。</exception>
    /// <exception cref="HttpRequestException">由于网络问题，操作失败。</exception>
    public static async Task<ListPackage<NewsInfo>> SearchNewsAsync(string keyword, string lastCid)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            throw new ArgumentNullException(nameof(keyword), "搜索关键字不能为 null 或空白。");
        }

        if (string.IsNullOrWhiteSpace(lastCid))
        {
            throw new ArgumentNullException(nameof(lastCid), $"“{nameof(lastCid)}”不能为 null 或空白。");
        }

        Stream jsonStream = await HttpClientProvider.HttpClient.GetStreamAsync($"search/news?keyword={WebUtility.UrlEncode(keyword)}&lastCid={lastCid}");
        ResponsePackage<ListPackage<NewsInfo>> result = await JsonSerializer.DeserializeAsync(jsonStream, MsrSerializerContext.Default.ResponsePackageListPackageNewsInfo);

        if (result.IsSuccess())
        {
            return result.Data;
        }
        else
        {
            throw new ArgumentOutOfRangeException($"传入参数错误\n错误代码：{result.Code}\n错误信息：{result.Message}");
        }
    }
}

