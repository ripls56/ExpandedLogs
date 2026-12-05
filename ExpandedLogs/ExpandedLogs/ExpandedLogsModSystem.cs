using Newtonsoft.Json;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Text;
using System.Threading;
using System;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;
using Vintagestory.API.Server;
using Vintagestory.API.Util;
using ExpandedLogs;

namespace ExpandedLogs
{
    public class ExpandedLogsModSystem : ModSystem
    {
        private EventManager _eventManager;
        private Timer _timer;
        private Config _config;
        private const string ConfigFileName = "expandedlogs.json";

        public override void Start(ICoreAPI api)
        {
            api.Logger.Notification("Expanded logs start");
            var config = api.LoadModConfig<Config>(ConfigFileName);
            if (config == null)
            {
                api.Logger.Error(
                    "[ExpandedLogs]: expandedlogs.json not found in mod config folder."
                );
                api.Logger.Notification("[ExpandedLogs]: loaded default config");
                config = api.Assets.Get<Config>(
                    new AssetLocation("expandedlogs", "config/" + ConfigFileName)
                );
            }

            this._config = config;
            Console.WriteLine("[ExpandedLogs]: config loaded successfully. " + config);
        }

        public override void StartServerSide(ICoreServerAPI api)
        {
            try
            {
                _eventManager = new(api);

                if (_config.LogEvents.ShowAudit)
                {
                    api.Logger.EntryAdded += _eventManager.Logger_EntryAdded;
                }

                api.Event.ServerRunPhase(
                    EnumServerRunPhase.RunGame,
                    () =>
                    {
                        TimerCallback tm = _eventManager.GetAllOnlinePlayersCoords;
                        var delay = TimeSpan.FromSeconds(_config.PlayerCoords.StartDelay);
                        var interval = TimeSpan.FromSeconds(_config.PlayerCoords.Interval);
                        _timer = new(
                            tm,
                            null,
                            delay,
                            interval
                        );
                    }
                );

                // Block events
                foreach (var logEvent in _config.LogEvents.BlockEvents)
                {
                    switch (logEvent)
                    {
                        case "DidPlaceBlock":
                            api.Event.DidPlaceBlock += _eventManager.Event_DidPlaceBlock;
                            break;
                        case "DidBreakBlock":
                            api.Event.DidBreakBlock += _eventManager.Event_DidBreakBlock;
                            break;
                        case "DidUseBlock":
                            api.Event.DidUseBlock += _eventManager.Event_DidUseBlock;
                            break;
                        case "BreakBlock":
                            api.Event.BreakBlock += _eventManager.Event_BreakBlock;
                            break;
                    }
                }

                // Player events
                foreach (var logEvent in _config.LogEvents.PlayerEvents)
                {
                    switch (logEvent)
                    {
                        case "PlayerChat":
                            api.Event.PlayerChat += _eventManager.Event_PlayerChat;
                            break;
                        case "PlayerDeath":
                            api.Event.PlayerDeath += _eventManager.Event_PlayerDeath;
                            break;
                        case "PlayerRespawn":
                            api.Event.PlayerRespawn += _eventManager.Event_PlayerRespawn;
                            break;
                        case "OnPlayerInteractEntity":
                            api.Event.OnPlayerInteractEntity += _eventManager
                                .Event_OnPlayerInteractEntity;
                            break;
                    }
                }

                //api.Event.AfterActiveSlotChanged += Event_AfterActiveSlotChanged;

                // Chunk events
                foreach (var logEvent in _config.LogEvents.ChunkEvents)
                {
                    switch (logEvent)
                    {
                        case "ChunkDirty":
                            api.Event.ChunkDirty += _eventManager.Event_ChunkDirty;
                            break;
                        case "ChunkColumnLoaded":
                            api.Event.ChunkColumnLoaded += _eventManager.Event_ChunkColumnLoaded;
                            break;
                    }
                }

                LogPosUtils.api = api;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ExpandedLogs] {ex}");
            }
        }

        public override void Dispose()
        {
            _timer.Dispose();
            base.Dispose();
        }
    }
}