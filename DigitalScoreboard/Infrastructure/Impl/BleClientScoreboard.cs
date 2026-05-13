using Shiny.BluetoothLE;

namespace DigitalScoreboard.Infrastructure.Impl;


public class BleClientScoreboard(
    string localName,
    IPeripheral peripheral,
    AppSettings settings,
    RuleSet rules
) : AbstractScoreboard(
    localName,
    rules,
    ScoreboardType.BleClient,
    new(settings.HomeTeam, 0, rules.MaxTimeouts),
    new(settings.AwayTeam, 0, rules.MaxTimeouts)
), IDisposable
{
    IDisposable? notifySub;

    public async Task Connect(CancellationToken ct = default)
    {
        await peripheral.ConnectAsync(null, ct, TimeSpan.FromSeconds(20));

        this.notifySub = peripheral
            .NotifyCharacteristic(Constants.GameServiceUuid, Constants.GameCharacteristicUuid)
            .Where(x => x?.Data != null)
            .Subscribe(x => this.SetFromPacket(x.Data!));
    }

    public void Dispose()
        => this.notifySub?.Dispose();

    public override IObservable<bool> WhenConnectedChanged()
        => peripheral
            .WhenStatusChanged()
            .Select(x => x == ConnectionState.Connected);

    protected override Task Write(byte[] data) => peripheral
        .WriteCharacteristicAsync(
            Constants.GameServiceUuid,
            Constants.GameCharacteristicUuid,
            data,
            true
        );
}
