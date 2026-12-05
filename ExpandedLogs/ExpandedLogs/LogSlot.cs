using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vintagestory.API.Common;

namespace ExpandedLogs
{
    /// <summary>
    /// Used in logger instead of <see cref="ItemSlot"/> because of shit ton of textures and other things
    /// </summary>
    class LogSlot
    {
        /// <summary>
        /// Slot number
        /// </summary>
        public string Slot;

        /// <summary>
        /// Stack size
        /// </summary>
        public int StackSize;

        public string Code;

        /// <summary>
        /// Just map function, map from ingame <see cref="ItemSlot"/> to <see cref="LogSlot"/>
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public static LogSlot FromGameSlot(ItemSlot item)
        {
            return new LogSlot
            {
                Slot = item.BackgroundIcon,
                StackSize = item.StackSize,
                Code = item.Itemstack?.Collectible?.Code.ToString()
            };
        }
    }
}