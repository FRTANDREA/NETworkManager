namespace NETworkManager.Profiles;

/// <summary>
///     An additional IPv4 address and its subnet mask stored in a network interface profile.
/// </summary>
public class ProfileNetworkInterfaceIPAddress
{
    public string IPAddress { get; set; }

    public string Subnetmask { get; set; }
}
