using MonsterSiren.Api.Models.Album;
using MonsterSiren.Api.Models.Song;

namespace MonsterSiren.Api.Test;

public class AlbumServiceTest
{
    [Fact]
    public async Task GetAllAlbum()
    {
        IEnumerable<AlbumInfo> result = await AlbumService.GetAllAlbumsAsync();
        Assert.NotEmpty(result);

        Assert.All(result, item =>
        {
            Assert.False(string.IsNullOrWhiteSpace(item.Cid));
            Assert.False(string.IsNullOrWhiteSpace(item.Name));
            Assert.False(string.IsNullOrWhiteSpace(item.CoverUrl));

            Assert.NotNull(item.Artistes);
            Assert.All(item.Artistes, artist => Assert.False(string.IsNullOrWhiteSpace(artist)));
        });
    }

    [Fact]
    public async Task GetAlbumInfo()
    {
        AlbumInfo sample = new(cid: "8930",
                               name: "登临意OST",
                               intro: "可在我眼中，这“百年”也是三万多个日夜。\n是每一次军情急报，每一次斥候出关，每一次信使归来。",
                               belong: "arknights",
                               coverUrl: "https://web.hycdn.cn/siren/pic/20230116/c1a5358fb552b3c51e9d201ab7f17ce2.jpg",
                               coverDeUrl: "https://web.hycdn.cn/siren/pic/20230116/cfba437eb3f4169f76538b7cb4302226.jpg",
                               artistes: ["塞壬唱片-MSR"]);

        // 8930 - 登临意OST
        AlbumInfo result = await AlbumService.GetAlbumInfoAsync("8930");
        Assert.Equal(sample, result);
    }
    
    [Fact]
    public async Task GetAlbumDetail()
    {
        AlbumDetail sample = new(
            cid: "8930",
            name: "登临意OST",
            intro: "可在我眼中，这“百年”也是三万多个日夜。\n是每一次军情急报，每一次斥候出关，每一次信使归来。",
            belong: "arknights",
            coverUrl: "https://web.hycdn.cn/siren/pic/20230116/c1a5358fb552b3c51e9d201ab7f17ce2.jpg",
            coverDeUrl: "https://web.hycdn.cn/siren/pic/20230116/cfba437eb3f4169f76538b7cb4302226.jpg",
            songs: [
                    new SongInfo(cid: "048710", name: "登临意", artists: ["塞壬唱片-MSR"], albumCid: null),
                    new SongInfo(cid: "514559", name: "访孤城", artists: ["塞壬唱片-MSR"], albumCid: null),
                    new SongInfo(cid: "880344", name: "度关山", artists: ["塞壬唱片-MSR"], albumCid: null),
                    new SongInfo(cid: "461167", name: "挽流云", artists: ["塞壬唱片-MSR"], albumCid: null),
            ]
         );
        // 8930 - 登临意OST
        AlbumDetail result = await AlbumService.GetAlbumDetailedInfoAsync("8930");
        Assert.Equal(sample, result);
    }
}
