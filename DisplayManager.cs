using System.Text;
using DisplayKit.Elements;
using DisplayKit.Enums;
using LabApi.Features.Extensions.DisplayKit;
using LabApi.Features.Wrappers;
using MEC;
using NorthwoodLib.Pools;
using PlayerRoles;
using Respawning;
using Respawning.Waves;
using UnityEngine;
using UnityEngine.UIElements;
using UserSettings.ServerSpecific;
using Logger = LabApi.Features.Console.Logger;

namespace Timers
{
    public static class DisplayManager
    {
        private static Config Config => Plugin.Instance.Config;
        private static Translation Translation => Plugin.Instance.Translation;

        private static MtfWave? NtfWave => RespawnWaves.PrimaryMtfWave;
        private static MiniMtfWave? NtfMiniWave => RespawnWaves.MiniMtfWave;
        private static ChaosWave? ChaosWave => RespawnWaves.PrimaryChaosWave;
        private static MiniChaosWave? ChaosMiniWave => RespawnWaves.MiniChaosWave;

        public static DisplayCanvas Canvas = null!;

        private static DisplayText LeftText = null!;

        private static DisplayText RightText = null!;
        
        public static void CreateCanvas()
        {
            Canvas = DisplayCanvas.Create();
            Canvas.DefaultVisibility = CanvasVisibility.Hidden;

            Canvas.WithWidth(new(100, LengthUnit.Percent));
            Canvas.WithFont(new Length(30, LengthUnit.Pixel), FontType.RobotoThin);
            Canvas.WithTextColor(Color.white);
            Canvas.WithMarginTop(new(2.5f, LengthUnit.Percent));
            Canvas.CenterChildren();

            DisplayElement root = Canvas.AddElement();

            root.WithWidth(new(35.5f, LengthUnit.Percent));
            root.FlexRow();
            root.JustifyContent(Justify.SpaceBetween);

            DisplayElement leftElement = root.AddElement();
            LeftText = leftElement.AddText();

            DisplayElement rightElement = root.AddElement();
            RightText = rightElement.AddText();
            
            Canvas.Spawn();
        }
        
        public static void ShowDisplay(this Player player)
        {
            SSTwoButtonsSetting setting;

            try
            {
                setting = ServerSpecificSettingsSync.GetSettingOfUser<SSTwoButtonsSetting>(player.ReferenceHub,
                    Plugin.Instance.Setting.SettingId);
            }
            catch (NullReferenceException)
            {
                return;
            }

            if (setting == null)
                return;

            if (setting.SyncIsB)
                return;

            Canvas.Show(player.ReferenceHub);
        }

        private static TimeSpan NtfRespawnTime()
        {
            if (NtfMiniWave != null && !NtfMiniWave.Base.Timer.IsPaused) return TimeSpan.FromSeconds(NtfMiniWave.TimeLeft);

            return NtfWave != null ? TimeSpan.FromSeconds(NtfWave.TimeLeft) : TimeSpan.Zero;
        }

        private static TimeSpan ChaosRespawnTime()
        {
            if (ChaosMiniWave != null && !ChaosMiniWave.Base.Timer.IsPaused) return TimeSpan.FromSeconds(ChaosMiniWave.TimeLeft);

            return ChaosWave != null ? TimeSpan.FromSeconds(ChaosWave.TimeLeft) : TimeSpan.Zero;
        }

        private static string TimerText(TimeSpan timer)
        {
            return Translation.Timer.Replace("{minutes}", timer.Minutes.ToString("D1"))
                .Replace("{seconds}", timer.Seconds.ToString("D2"));
        }

        public static IEnumerator<float> SetTimersLoop()
        {
            while (Round.IsRoundInProgress)
            {
                yield return Timing.WaitForSeconds(1);
                TimeSpan ntfTime = NtfRespawnTime() + TimeSpan.FromSeconds(18);
                if (ntfTime < TimeSpan.Zero) ntfTime = TimeSpan.Zero;
                TimeSpan chaosTime = ChaosRespawnTime() + TimeSpan.FromSeconds(13);
                if (chaosTime < TimeSpan.Zero) chaosTime = TimeSpan.Zero;

                LeftText.Content = TimerText(ntfTime);
                RightText.Content = TimerText(chaosTime);

                SpawnableWaveBase? next = WaveManager._nextWave;
                
                if (next == null)
                    continue;

                switch (next.TargetFaction)
                {
                    case Faction.FoundationStaff when ntfTime.TotalSeconds <= 18:
                        RightText.WithTextColor(Color.white);
                        LeftText.WithTextColor(Config.NtfSpawnColor);
                        break;
                    case Faction.FoundationEnemy when chaosTime.TotalSeconds <= 13:
                        LeftText.WithTextColor(Color.white);
                        RightText.WithTextColor(Config.ChaosSpawnColor);
                        break;
                    case Faction.SCP:
                    case Faction.Unclassified:
                    case Faction.Flamingos:
                        break;
                    default:
                        LeftText.WithTextColor(Color.white);
                        RightText.WithTextColor(Color.white);
                        break;
                }
            }
        }
    }
}