using MonsterSiren.Api.Models.Song;

namespace MonsterSiren.Api.Test;

public class SongServiceTest
{
    [Fact]
    public async Task GetSongDetail()
    {
        // 880368 - Magic Theorem
        SongDetail magicTheoremSongDetail = await SongService.GetSongDetailedInfoAsync("880368");
        Assert.Equal("880368", magicTheoremSongDetail.Cid);
        Assert.Equal("Magic Theorem", magicTheoremSongDetail.Name);
        Assert.Equal("2461", magicTheoremSongDetail.AlbumCid);
        Assert.Equal(["塞壬唱片-MSR"], magicTheoremSongDetail.Artists);
        Assert.False(string.IsNullOrWhiteSpace(magicTheoremSongDetail.LyricUrl));
        Assert.False(string.IsNullOrWhiteSpace(magicTheoremSongDetail.SourceUrl));
        Assert.True(string.IsNullOrWhiteSpace(magicTheoremSongDetail.MvUrl));
        Assert.True(string.IsNullOrWhiteSpace(magicTheoremSongDetail.MvCoverUrl));
    }
    
    [Fact]
    public async Task GetAllSong()
    {
        ListPackage<SongInfo> songInfos = await SongService.GetAllSongsAsync();
        Assert.NotEmpty(songInfos.List);
        Assert.NotNull(songInfos.AutoplaySongCid);

        Assert.All(songInfos.List, item =>
        {
            Assert.False(string.IsNullOrWhiteSpace(item.Cid));
            Assert.False(string.IsNullOrWhiteSpace(item.Name));
            Assert.False(string.IsNullOrWhiteSpace(item.AlbumCid));

            Assert.NotNull(item.Artists);
            Assert.All(item.Artists, artist => Assert.False(string.IsNullOrWhiteSpace(artist)));
        });
    }
}
