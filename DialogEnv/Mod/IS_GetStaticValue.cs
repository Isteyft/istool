using System.Collections.Generic;
using System.IO;
using KBEngine;
using SkySwordKill.Next.DialogSystem;
using SkySwordKill.NextMoreCommand.Utils;

namespace top.Isteyft.MCS.IsTools.DialogEnv.Mod
{
    [DialogEnvQuery("IS_GetStaticValue")]
    public class IS_GetStaticValue : IDialogEnvQuery
    {
        private static List<DirectoryInfo> _mods;

        public object Execute(DialogEnvQueryContext context)
        {
            return GlobalValue.Get(context.GetMyArgs(0, 0));
        }
    }
}