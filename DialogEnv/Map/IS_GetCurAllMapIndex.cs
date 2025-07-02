using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SkySwordKill.Next.DialogEvent;
using SkySwordKill.Next.DialogSystem;

namespace top.Isteyft.MCS.IsTools.DialogEnv.Map
{
    [DialogEnvQuery("IS_GetCurAllMapIndex")]
    public class IS_GetCurAllMapIndex : IDialogEnvQuery
    {
        public object Execute(DialogEnvQueryContext context)
        {

            return PlayerEx.Player.NowMapIndex;
        }
    }
}
