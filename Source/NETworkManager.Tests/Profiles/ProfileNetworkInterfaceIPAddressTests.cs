using NETworkManager.Profiles;
using Xunit;

namespace NETworkManager.Tests.Profiles;

public class ProfileNetworkInterfaceIPAddressTests
{
    [Fact]
    public void ProfileCopy_ClonesAdditionalIPAddresses()
    {
        var profile = new ProfileInfo
        {
            NetworkInterface_AdditionalIPAddresses =
            [
                new ProfileNetworkInterfaceIPAddress
                {
                    IPAddress = "192.168.10.20",
                    Subnetmask = "/24"
                }
            ]
        };

        var copy = new ProfileInfo(profile);

        var copiedAddress = Assert.Single(copy.NetworkInterface_AdditionalIPAddresses);
        Assert.NotSame(profile.NetworkInterface_AdditionalIPAddresses[0], copiedAddress);
        Assert.Equal("192.168.10.20", copiedAddress.IPAddress);
        Assert.Equal("/24", copiedAddress.Subnetmask);

        copiedAddress.IPAddress = "10.0.0.20";

        Assert.Equal("192.168.10.20", profile.NetworkInterface_AdditionalIPAddresses[0].IPAddress);
    }

    [Fact]
    public void ProfileCopy_NullAdditionalIPAddresses_BecomesEmptyList()
    {
        var profile = new ProfileInfo
        {
            NetworkInterface_AdditionalIPAddresses = null
        };

        var copy = new ProfileInfo(profile);

        Assert.Empty(copy.NetworkInterface_AdditionalIPAddresses);
    }
}
