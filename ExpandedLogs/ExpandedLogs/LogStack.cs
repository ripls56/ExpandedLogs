using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vintagestory.API.Common;

namespace ExpandedLogs
{
    /// <summary>
    /// Used in logger instead of <see cref="ItemStack"/> because of shit ton of textures and other things
    /// </summary>
    class LogStack
    {
        public int StackSize;
        public string Code;

        /// <summary>
        /// Just map function, map from ingame <see cref="ItemSlot"/> to <see cref="LogSlot"/>
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public static LogStack FromGameStack(ItemStack item)
        {
            return new LogStack()
            {
                StackSize = item.StackSize,
                Code = item.Collectible?.Code.ToString()
            };
        }
    }
}