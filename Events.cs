using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.CustomHandlers;
using LabApi.Features.Console;
using LabApi.Features.Wrappers;
using MEC;
using PlayerRoles;
using UserSettings.ServerSpecific;

namespace Timers
{
    public class Events : CustomEventsHandler
    {
        public override void OnPlayerJoined(PlayerJoinedEventArgs ev) =>
            ServerSpecificSettingsSync.SendToPlayer(ev.Player.ReferenceHub);

        public override void OnPlayerChangedRole(PlayerChangedRoleEventArgs ev)
        {
            if (ev.NewRole.Team != Team.Dead)
            {
                DisplayManager.Canvas.Hide(ev.Player.ReferenceHub);
                return;
            }
            
            ev.Player.ShowDisplay();
        }

        public override void OnServerRoundStarted() =>
            Timing.RunCoroutine(DisplayManager.SetTimersLoop());

        public static void OnSettingUpdated(ReferenceHub hub, ServerSpecificSettingBase setting)
        {
            if (setting is not SSTwoButtonsSetting buttons || buttons.SettingId != Plugin.Instance.Setting.SettingId)
                return;

            if (buttons.SyncIsB)
                DisplayManager.Canvas.Hide(hub);
            else if (hub.roleManager.CurrentRole.Team == Team.Dead && Round.IsRoundStarted) 
            {
                Player.Get(hub).ShowDisplay();
            }
            
            Logger.Debug($"Player settings updated, round is {(Round.IsRoundStarted ? "started" : "not started")}", Plugin.Instance.Config.Debug);
        }

        public override void OnServerRoundRestarted()
        {
            DisplayManager.Canvas.Destroy();
        }

        public override void OnServerWaitingForPlayers()
        {
            DisplayManager.CreateCanvas();
        }
    }
}