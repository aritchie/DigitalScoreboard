using DigitalScoreboard.Infrastructure.Impl;
using Shiny.BluetoothLE.Hosting;
using Shiny.BluetoothLE.Hosting.Managed;

namespace DigitalScoreboard.Infrastructure;


[BleGattCharacteristic(Constants.GameServiceUuid, Constants.GameCharacteristicUuid)]
public class GameBleGattCharacteristic(
    ILogger<GameBleGattCharacteristic> logger,
    IScoreboardManager scoreboardManager
) : BleGattCharacteristic
{
    IDisposable? gameSub;


    public override async Task OnSubscriptionChanged(IPeripheral peripheral, bool subscribed)
    {
        var host = (IBleHostInput)scoreboardManager.Current!;

        var ch = this.Characteristic.SubscribedCentrals.Count == 0
            ? null
            : this.Characteristic;

        await host.SetCharacteristic(ch);
    }


    public override Task<GattState> OnWrite(WriteRequest request)
    {
        ((IBleHostInput) scoreboardManager.Current!).OnWriteReceived(request.Data);
        
        return Task.FromResult(GattState.Success);
    }
}
