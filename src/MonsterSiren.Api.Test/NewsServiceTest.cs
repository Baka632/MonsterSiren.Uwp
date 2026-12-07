using MonsterSiren.Api.Models.News;

namespace MonsterSiren.Api.Test;

public class NewsServiceTest
{
    [Fact]
    public async Task GetRecommendedNews()
    {
        IEnumerable<RecommendedNewsInfo> result = await NewsService.GetRecommendedNewsAsync();
        Assert.NotEmpty(result);

        Assert.All(result, info =>
        {
            Assert.False(string.IsNullOrWhiteSpace(info.Title));
            Assert.False(string.IsNullOrWhiteSpace(info.CoverUrl));
            Assert.False(string.IsNullOrWhiteSpace(info.Data));
            Assert.False(string.IsNullOrWhiteSpace(info.Cover.Path));
            Assert.NotNull(info.Description);
            // info.Type 的含义未知，官网上也没有使用这个属性。
        });
    }

    [Fact]
    public async Task GetNewsList()
    {
        bool isEnd = false;
        ListPackage<NewsInfo> result = await NewsService.GetNewsListAsync();

        while (!isEnd)
        {
            Assert.NotEmpty(result.List);

            Assert.All(result.List, item =>
            {
                Assert.False(string.IsNullOrWhiteSpace(item.Cid));
                Assert.False(string.IsNullOrWhiteSpace(item.Title));
#if NET10_0_OR_GREATER
                Assert.True(Enum.IsDefined(item.Category));
#else
                Assert.True(Enum.IsDefined(typeof(NewsCategory), item.Category));
#endif
                Assert.NotEqual(default, item.Date);
            });

            Assert.NotNull(result.IsEnd);

            if (result.IsEnd.Value)
            {
                isEnd = true;
            }
            else
            {
                string lastCid = result.List.Last().Cid;
                result = await NewsService.GetNewsListAsync(lastCid);
            }
        }
    }

    [Fact]
    public async Task GetDetailedNewsInfo()
    {
        NewsDetail ausNewsDetail = new()
        {
            Cid = "605965",
            Title = "#AUS小屋",
            Category = (int)NewsCategory.ArtistState,
            Author = "塞壬唱片",
            Date = DateTimeOffset.Parse("2023-02-28"),
            Content = "\u003Cp\u003E\u003C/p\u003E\u003Cdiv class=\"media-wrap image-wrap\"\u003E\u003Cimg id=\"ec30e010f3932ed5006d2264a130959a\" title=\"2.28.jpg\" alt=\"2.28.jpg\" poster=\"\" src=\"https://web.hycdn.cn/siren/pic/20230228/ec30e010f3932ed5006d2264a130959a.jpg\"/\u003E\u003C/div\u003E\u003Cp\u003E嗨，各位，这个冬天过得怎么样？\u003C/p\u003E\u003Cp\u003E我们一直呆在室内，眼看着春天到来，再不出门，雪就要化了，于是大家都被dan拉着去比赛堆雪人。虽然能动弹动弹是很不错，但“这是为了阻止alty祸害厨房”这句话就很多余了不是吗！\u003C/p\u003E\u003Cp\u003E我和frost堆到一半，决定给雪人戴一个耳朵头箍，frost还把围巾也围上去了，造就了一个可爱的卡特斯。就在我们以为赢定了的时候，回头看见dan正站在一个巨大的雪人旁边手舞足蹈。呃，不得不说气势很惊人，有一瞬间甘拜下风的念头。\u003C/p\u003E\u003Cp\u003E但是看了看被惊到的aya旁边的……小雪人，我觉得我和frost的雪人至少没有垫底。\u003C/p\u003E"
        };
        // 605965 - #AUS小屋 - https://monster-siren.hypergryph.com/info/605965
        NewsDetail result = await NewsService.GetDetailedNewsInfoAsync("605965");

        Assert.Equal(ausNewsDetail, result);
    }
}
