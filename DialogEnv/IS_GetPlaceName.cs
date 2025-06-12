using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SkySwordKill.Next.DialogEvent;
using SkySwordKill.Next.DialogSystem;

namespace top.Isteyft.MCS.IsTools.DialogEnv
{
    [DialogEnvQuery("IS_GetPlaceName")]
    public class IS_GetPlaceName : IDialogEnvQuery
    {
        public object Execute(DialogEnvQueryContext context)
        {
            return top.Isteyft.MCS.IsTools.Util.WarpUtils.GetPlaceName();
        }
    }
}
