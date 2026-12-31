using PlainStart.Core.Settings;

namespace PlainStart.Tests.Settings;

public class PackageRootTests
{
    const string Root = @"C:\Program Files\WindowsApps\PlainStart_1.0.0.0_x64__abc";

    [Theory]
    [InlineData(Root + @"\PlainStart.exe")]
    [InlineData(@"c:\program files\windowsapps\plainstart_1.0.0.0_x64__ABC\PlainStart.exe")]
    public void Own_files_are_inside(string exe) => Assert.True(PackageRoot.Contains(Root, exe));

    [Fact]
    public void Trailing_separator_does_not_matter() => Assert.True(PackageRoot.Contains(Root + @"\", Root + @"\PlainStart.exe"));

    [Theory]
    [InlineData(@"C:\Users\me\AppData\Local\Programs\PlainStart\PlainStart.exe")] // started by another packaged app
    [InlineData(Root + @"-other\PlainStart.exe")]
    [InlineData(null)]
    public void Other_programs_are_not(string? exe) => Assert.False(PackageRoot.Contains(Root, exe));

    [Fact]
    public void No_package_means_no() => Assert.False(PackageRoot.Contains(null, Root + @"\PlainStart.exe"));
}
