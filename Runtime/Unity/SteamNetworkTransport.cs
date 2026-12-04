using Fomoxa.Networking.Steam;
using Fomoxa.Networking.Transports;
using UnityEngine;

namespace Fomoxa.Unity.Steam
{
    [Icon("Packages/com.fomoxa.networking/Editor/Icons/FomoxaIcon.png")]
    public sealed class SteamNetworkTransport : NetworkTransport
    {
        public override ITransportFactory CreateFactory() => new SteamTransportFactory(new SteamworksSockets());
    }
}
