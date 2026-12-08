using Gum.Forms.Controls;
using JairLib;
using JairLib.QuestCore;
using Microsoft.Xna.Framework;
using SupremeBroccoli.Components;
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

        internal static DialogueScreen OpenGumUI(KeyObjective _ko, DialogueScreen dialogueScreen)
        {
            var playerctx = RpgPlayer.PlayerOverworld;

            if (!_ko.isPlayerInteracting())
                return dialogueScreen;
            //playerctx.interactWithBox();

            if (!dialogueScreen.IsEnabled)
            {
                dialogueScreen.IsEnabled = true;
                dialogueScreen.IsFocused = true;
                dialogueScreen.NameplateComponentInstance.SpeakerNamePlate.Text = _ko.identifier;
                dialogueScreen.DialogueBox.Show(_ko.Dialog[_ko.CurrentDialogIndex].Text); // this needss to be replaced with the list of dialogue in the json file
                dialogueScreen.AddToRoot();
            }
            else
            {

                dialogueScreen.IsFocused = false;
                dialogueScreen.IsEnabled = false;
                dialogueScreen.ResponseInstance.StackPanel = new();
                dialogueScreen.DialogueBox.Close();
                dialogueScreen.RemoveFromRoot();
            }

            return dialogueScreen;
        }

        internal static void AcceptQuestButtonFunctionality(QuestOnBoard qob, QuestSystem quest)
        {
            var tempQuest = RpgPlayer.CurrentQuest;
            RpgPlayer.CurrentQuest = quest.CurrentQuest;
            RpgPlayer.CurrentQuest.questAtlas = tempQuest.questAtlas;
            foreach (var ko in RpgPlayer.CurrentQuest.KvpQuests)
            {
                ko.Value.Animations = ko.Value.LoadAnimations();
            }
            qob.AcceptQuestButton.IsEnabled = false;
            qob.RejectQuestButton.IsEnabled = true;
        }
    }
}
