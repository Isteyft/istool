using System.Collections.Generic;
using System.IO;
using KBEngine;
using SkySwordKill.Next.DialogSystem;
using SkySwordKill.NextMoreCommand.Utils;

namespace top.Isteyft.MCS.IsTools.DialogEnv.MenPai
{
    [DialogEnvQuery("IS_GetMenPai")]
    public class IS_GetMenPai : IDialogEnvQuery
    {
        private static List<DirectoryInfo> _mods;

        public object Execute(DialogEnvQueryContext context)
        {

            return PlayerEx.Player.menPai;
        }
    }
}