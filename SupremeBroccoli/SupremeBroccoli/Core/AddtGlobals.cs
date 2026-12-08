using Gum.Forms.Controls;
using JairLib;
using JairLib.QuestCore;
using SupremeBroccoli.Components.Controls;
using SupremeBroccoli.Screens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupremeBroccoli.Core
{
    public static class AddtGlobals
    {
        public static List<Gum.GueDeriving.TextRuntime> ResponseRuntimesAsList = new List<Gum.GueDeriving.TextRuntime>();

        internal static Gum.Forms.Controls.StackPanel ClearResponses(DialogPrompt _dialog, DialogueScreen dialogueScreen)
        {
            if (_dialog.Responses == null)
                return dialogueScreen.ResponseInstance.StackPanel;
            if (dialogueScreen.IsFocused)
                return dialogueScreen.ResponseInstance.StackPanel;


            if (!dialogueScreen.IsFocused)
            {
                foreach (var response in dialogueScreen.ResponseInstance.StackPanel.Children)
                {
                    //if (dialogueScreen.ResponseInstance.StackPanel.)

                    dialogueScreen.ResponseInstance.StackPanel.RemoveChild(response);
                }
                ResponseRuntimesAsList.Clear();
            }

            return dialogueScreen.ResponseInstance.StackPanel;
        }

        internal static PlayerState ResetStateViaScreen(DialogueScreen dialogueScreen)
        {
            if (dialogueScreen.IsEnabled)
                return PlayerState.InCommunication;
            else if (!dialogueScreen.IsEnabled && RpgPlayer.PlayerOverworld.state != PlayerState.Walking)
                return PlayerState.Waiting;
            return RpgPlayer.PlayerOverworld.state;
        }
    }
}
