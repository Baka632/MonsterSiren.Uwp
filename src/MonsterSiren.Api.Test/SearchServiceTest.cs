using MonsterSiren.Api.Models.Album;
using MonsterSiren.Api.Models.News;

namespace MonsterSiren.Api.Test;

public class SearchServiceTest
{
    [Fact]
    public async Task SearchAlbumAndNews()
    {
        const string keyword = "Spark";
        SearchAlbumAndNewsResult result = await SearchService.SearchAlbumAndNewsAsync(keyword);

        Assert.NotEmpty(result.Albums.List);
        Assert.NotEmpty(result.News.List);

        await SearchAlbumCore(keyword, result.Albums);
        await SearchNewsCore(keyword, result.News);
    }

    [Fact]
    public async Task SearchAlbum()
    {
        const string keyword = "OST";
        ListPackage<AlbumInfo> result = await SearchService.SearchAlbumAsync(keyword);
        await SearchAlbumCore(keyword, result);
    }

    private static async Task SearchAlbumCore(string keyword, ListPackage<AlbumInfo> result)
    {
        bool isEnd = false;

        while (!isEnd)
        {
            Assert.NotEmpty(result.List);

            Assert.All(result.List, info =>
            {
                Assert.False(string.IsNullOrWhiteSpace(info.Cid));
                Assert.False(string.IsNullOrWhiteSpace(info.Name));
                Assert.False(string.IsNullOrWhiteSpace(info.CoverUrl));
                Assert.NotNull(info.Artistes);
                Assert.All(info.Artistes, artist => Assert.False(string.IsNullOrWhiteSpace(artist)));
            });

            Assert.NotNull(result.IsEnd);

            if (result.IsEnd.Value)
            {
                isEnd = true;
            }
            else
            {
                string lastCid = result.List.Last().Cid;
                result = await SearchService.SearchAlbumAsync(keyword, lastCid);
            }
        }
    }

    [Fact]
    public async Task SearchNews()
    {
        const string keyword = "D.D.D";
        ListPackage<NewsInfo> result = await SearchService.SearchNewsAsync(keyword);
        await SearchNewsCore(keyword, result);
    }

    private static async Task SearchNewsCore(string keyword, ListPackage<NewsInfo> result)
    {
        bool isEnd = false;

        while (!isEnd)
        {
            Assert.NotEmpty(result.List);

            Assert.All(result.List, info =>
            {
                Assert.False(string.IsNullOrWhiteSpace(info.Cid));
                Assert.False(string.IsNullOrWhiteSpace(info.Title));
#if NET10_0_OR_GREATER
            Assert.True(Enum.IsDefined(info.Category));
#else
                Assert.True(Enum.IsDefined(typeof(NewsCategory), info.Category));
#endif
                Assert.NotEqual(default, info.Date);
            });

            Assert.NotNull(result.IsEnd);

            if (result.IsEnd.Value)
            {
                isEnd = true;
            }
            else
            {
                string lastCid = result.List.Last().Cid;
                result = await SearchService.SearchNewsAsync(keyword, lastCid);
            }
        }
    }
}