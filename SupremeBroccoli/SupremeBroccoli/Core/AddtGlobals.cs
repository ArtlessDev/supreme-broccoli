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

        internal static StackPanel ClearResponses(DialogPrompt _dialog, DialogueScreen dialogueScreen)
        {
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
    }
}
