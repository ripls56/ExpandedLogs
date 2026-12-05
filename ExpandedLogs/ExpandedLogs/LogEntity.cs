using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.MathTools;

namespace ExpandedLogs
{
    /// <summary>
    /// Used in logger instead of <see cref="Entity"/> because of shit ton of textures and other things
    /// </summary>
    class LogEntity
    {
        public EnumEntityState State;
        public EntityStats Stats;
        public Vec3d Cords;

        /// <summary>
        /// Just map function, map from ingame <see cref="Entity"/> to <see cref="LogEntity"/>
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public static LogEntity FromGameEntity(Entity entity)
        {

            return new LogEntity
            {
                State = entity.State,
                Stats = entity.Stats,
                Cords = LogPosUtils.AbsToRel(entity.Pos.XYZ)
            };
        }
    }
}
