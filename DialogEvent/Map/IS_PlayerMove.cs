using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fungus;
using SkySwordKill.Next.DialogEvent;
using SkySwordKill.Next.DialogSystem;

namespace top.Isteyft.MCS.IsTools.DialogEvent.Map
{
    [DialogEvent("IS_PlayerMove")]
    public class IS_PlayerMove : IDialogEvent
    {
        public void Execute(DialogCommand command, DialogEnvironment env, Action callback)
        {
            //在大地图和副本和海上都有效，注意Index可用范围差异较大
            int index = command.GetInt(0);
            AvatarTransfer.Do(index);
            callback?.Invoke();
        }
    }
}
