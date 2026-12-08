using Gum.Forms.Controls;
using Gum.Forms.Controls.Games;
using Gum.Forms.DefaultVisuals.V3;
using JairLib;
using JairLib.QuestCore;
using JairLib.TileGenerators;
using JairLib.Utility;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;
using MonoGame.Extended.Screens;
using MonoGame.Extended.Screens.Transitions;
using RenderingLibrary;
using RenderingLibrary.Math.Geometry;
using SupremeBroccoli.Components;
using SupremeBroccoli.Core;
using System.Linq;

namespace SupremeBroccoli.Screens.Towns
{
    //town where the player begins
    public class Town_1 : GameScreen
    {
        #region local variables and screen constructor
        private new Game1 Game => (Game1)base.Game;
        MapBuilder mapTopLayer, mapBottomLayer, mapBlockerLayer;
        QuestSystem town_1_quest, town_1_quest_2;
        CustomGuiGroup town_1_gui;
        Rectangle To_Route_1 = new Rectangle(20 * Globals.TileSize, 26 * Globals.TileSize, 2 * Globals.TileSize, 2 * Globals.TileSize);
        Rectangle To_Route_3 = new Rectangle();
        public QuestBoardObject QuestBoardObjectInstance = new QuestBoardObject(new Rectangle(13 * Globals.TileSize, 13 * Globals.TileSize, 2 * Globals.TileSize, 2 * Globals.TileSize));
        DialogueScreen dialogueScreen = new DialogueScreen() { IsEnabled = false};
        public Town_1(Game game) : base(game)
        {
            UpdateWhenInactive = false;
            DrawWhenInactive = false;
        }
        #endregion

        #region load/draw/update
        public override void LoadContent()
        {
            base.LoadContent();
            Globals.Load();
            Globals.MainCamera = new OrthographicCamera(Game._graphics.GraphicsDevice);

            //non-work-pc
            mapBlockerLayer = new MapBuilder(ConfigStrings.town_1_blocker, 32, 32);
            mapBottomLayer = new MapBuilder(ConfigStrings.town_1_bottom, 32, 32);
            mapTopLayer = new MapBuilder(ConfigStrings.town_1_top, 32, 32);

            //work pc
            //mapBlockerLayer = new MapBuilder(@"C:\Code\MonogameStudy\supreme-broccoli\SupremeBroccoli\SupremeBroccoli\Content\tilemaps\town_1\worldMap_town_1_blocker_layer.csv", 32, 32);
            //mapBottomLayer = new MapBuilder(@"C:\Code\MonogameStudy\supreme-broccoli\SupremeBroccoli\SupremeBroccoli\Content\tilemaps\town_1\worldMap_town_1_bottom_layer.csv", 32, 32);
            //mapTopLayer = new MapBuilder(@"C:\Code\MonogameStudy\supreme-broccoli\SupremeBroccoli\SupremeBroccoli\Content\tilemaps\town_1\worldMap_town_1_top_layer.csv", 32, 32);

            ///THESE ARE OLD NOTES, RETAINING FOR REFERENCE
            ///need to add functionality to the buttons
            ///essentially just 'accept' and 'put back' quest options
            ///this will be a list of quests that the player can accept or decline
            ///and the player will only have access to one quest at a time, so if they accept a quest, 
            ///it will be added to their quest log and they will not be able to accept another quest 
            ///until they complete the current one

            RpgPlayer.SetFirstQuestAsCurrent(ConfigStrings.town_1_quest, Atlases.npcBatchOneAtlas);
            town_1_quest = new QuestSystem(ConfigStrings.town_1_quest, Atlases.npcBatchOneAtlas);
            town_1_quest_2 = new QuestSystem(ConfigStrings.town_1_quest_2, Atlases.npcBatchOneAtlas);
            town_1_quest.CurrentQuest.Load();
            town_1_quest_2.CurrentQuest.Load();
            for (int i = 0; i < RpgPlayer.CurrentQuest.KvpQuests.Count; i++)
            {
                var _reference = RpgPlayer.CurrentQuest.KvpQuests.ToArray();
                RpgPlayer.CurrentQuest.KvpQuests[_reference[i].Key].Animations = _reference[i].Value.LoadAnimations();

            }

            town_1_gui = new();
            var qob1 = new QuestOnBoard();
            qob1.QuestTitle.Text = town_1_quest.CurrentQuest.QuestIdentifier;//"lost cat";
            qob1.QuestDetails.Text = town_1_quest.CurrentQuest.QuestDetails;//"Old Lady Maguffette has lost her cat Madam Whispy, again. Cat is usually ";
            
            var qob2 = new QuestOnBoard();
            qob2.QuestTitle.Text = town_1_quest_2.CurrentQuest.QuestIdentifier;//"lost cat";
            qob2.QuestDetails.Text = town_1_quest_2.CurrentQuest.QuestDetails;//"Old Lady Maguffette has lost her cat Madam Whispy, again. Cat is usually ";

            qob1.AcceptQuestButton.Click += (sender, args) =>
            {
                var tempQuest = RpgPlayer.CurrentQuest;
                RpgPlayer.CurrentQuest = town_1_quest.CurrentQuest;
                RpgPlayer.CurrentQuest.questAtlas = tempQuest.questAtlas;
                //RpgPlayer.CurrentQuest = town_1_quest.CurrentQuest;
                foreach (var ko in RpgPlayer.CurrentQuest.KvpQuests)
                {
                    ko.Value.Animations = ko.Value.LoadAnimations();
                }
                qob1.AcceptQuestButton.IsEnabled = false;
                qob1.RejectQuestButton.IsEnabled = true;
            };
            qob2.AcceptQuestButton.Click += (sender, args) =>
            {
                RpgPlayer.CurrentQuest = town_1_quest_2.CurrentQuest;
                foreach (var ko in RpgPlayer.CurrentQuest.KvpQuests)
                {
                    ko.Value.Animations = ko.Value.LoadAnimations();
                }
                qob2.AcceptQuestButton.IsEnabled = false;
                qob2.RejectQuestButton.IsEnabled = true;
            };

            QuestBoardObjectInstance.QuestBoardGui.StackPanel.AddChild(qob1);
            QuestBoardObjectInstance.QuestBoardGui.StackPanel.AddChild(qob2);

            foreach (var ko in RpgPlayer.CurrentQuest.KvpQuests)
            {
                ko.Value.Animations = ko.Value.LoadAnimations();
            }
        }

        public override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);
            Game.CameraZoom();
            Game._spriteBatch.Begin(sortMode: SpriteSortMode.FrontToBack, transformMatrix: Globals.MainCamera.GetViewMatrix(), samplerState: SamplerState.PointClamp);

            //mapBottomLayer.DrawMapFromList(Game._spriteBatch);
            mapTopLayer.DrawMapFromList(Game._spriteBatch);

            foreach (KeyObjective ko in RpgPlayer.CurrentQuest.KvpQuests.Values)
            {
                Game._spriteBatch.DrawRectangle(ko.Collider2d, Color.White);
            }
            RpgPlayer.CurrentQuest.Draw(Game._spriteBatch, RpgPlayer.PlayerOverworld);
            town_1_quest.DrawCurrentQuestObjective(Game._spriteBatch, RpgPlayer.PlayerOverworld);
            town_1_quest_2.DrawCurrentQuestObjective(Game._spriteBatch, RpgPlayer.PlayerOverworld);

            QuestBoardObjectInstance.Draw(Game._spriteBatch);
            //player shadow
            //RpgPlayer.PlayerOverworld.Draw(Game._spriteBatch, Color.Black);
            RpgPlayer.PlayerOverworld.Draw(Game._spriteBatch);

            Game._spriteBatch.End();
            Game.GumUI.Draw();
        }
        public override void Update(GameTime gameTime)
        {
            Globals.Update(gameTime);
            Game.CameraZoom();
            //RpgPlayer.PlayerOverworld.Update(gameTime, mapTopLayer, mapBlockerLayer);
            //RpgPlayer.PlayerOverworld.DetectCollision(mapBlockerLayer);
            foreach(KeyObjective ko in RpgPlayer.CurrentQuest.KvpQuests.Values)
            {
                RpgPlayer.PlayerOverworld.DetectCollisionWithNPC(ko);
            }
            RpgPlayer.PlayerOverworld.Update(gameTime, mapTopLayer, mapBlockerLayer);
            mapBottomLayer.Update(gameTime, MapLayer.Background);
            mapTopLayer.Update(gameTime, MapLayer.Middleground);

            town_1_gui.update(gameTime);

            QuestBoardObjectInstance.Update(gameTime);


            foreach (var t in RpgPlayer.CurrentQuest.KvpQuests.Values)
            {
                if (!t.isPlayerInteracting())
                    continue;

                t.AssignNpcState(town_1_gui);
                t.Update(gameTime, RpgPlayer.PlayerOverworld);
                var currDialogIndex = t.CurrentDialogIndex;

                if (t.isPlayerInteracting())
                {
                    OpenGumUI( t, gameTime); //occurs once
                    RpgPlayer.PlayerOverworld.SetState(PlayerState.InCommunication);

                    if (t.Dialog[currDialogIndex].HasResponses())
                    {
                        foreach (var response in t.Dialog[currDialogIndex].Responses)
                        {
                            AddtGlobals.ResponseRuntimesAsList.Clear();
                            dialogueScreen.ResponseInstance.StackPanel.AddChild(DialogPrompt.AddTextRuntimes(response));
                            AddtGlobals.ResponseRuntimesAsList.Add(DialogPrompt.AddTextRuntimes(response));
                            //dialogueScreen.ResponseInstance.StackPanel.AddChild(t.Dialog[currDialogIndex].AddTextRuntimes(response));
                        }
                        //DialogBox dialogBox = ;
                    }

                    AddtGlobals.ClearResponses(t.Dialog[currDialogIndex], dialogueScreen);
                    //dialogueScreen.DialogueBox.OnLoseFocus();

                }


                if (t.rectangle.Intersects(RpgPlayer.PlayerOverworld.interactionBox) && dialogueScreen.IsEnabled)
                    t.CurrentAnimation.Update(gameTime);
            }

            town_1_quest.Update(gameTime, RpgPlayer.PlayerOverworld);
            town_1_quest_2.Update(gameTime, RpgPlayer.PlayerOverworld);

            GoToRoute_1();

            Game.GumUI.Update(gameTime);
            RpgPlayer.PlayerOverworld.SetState(AddtGlobals.ResetStateViaScreen(dialogueScreen));
            Globals.MainCamera.LookAt(RpgPlayer.PlayerOverworld.rectangle.Center.ToVector2());
            Globals.LockEKey = false;
        }

        public void OpenGumUI(KeyObjective _ko, GameTime gameTime)
        {
            var playerctx = RpgPlayer.PlayerOverworld;
            
            if (!_ko.isPlayerInteracting())
                return;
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

            return;
        }

        #endregion

        #region teleporters
        public void GoToRoute_1()
        {
            if (RpgPlayer.PlayerOverworld.rectangle.Intersects(To_Route_1))
            {
                int x = 13 * Globals.TileSize, 
                    y = 8 * Globals.TileSize;
                RpgPlayer.PlayerOverworld.Position = new(x, y);
                RpgPlayer.PlayerOverworld.rectangle = new(x, y, RpgPlayer.PLAYER_TILESIZE_IN_WORLD, RpgPlayer.PLAYER_TILESIZE_IN_WORLD);
                ScreenManager.CloseScreen();
                ScreenManager.ShowScreen(new Routes.Route_1(Game), new FadeTransition(GraphicsDevice, Color.Black, 0.5f));
            }
        }
        public void GoToRoute_3()
        {
            //TODO set correct position 
            if (RpgPlayer.PlayerOverworld.rectangle.Intersects(To_Route_1))
                ScreenManager.ShowScreen(new Routes.Route_3(Game), new FadeTransition(GraphicsDevice, Color.Black, 0.5f));
        }
        #endregion
    }
}
