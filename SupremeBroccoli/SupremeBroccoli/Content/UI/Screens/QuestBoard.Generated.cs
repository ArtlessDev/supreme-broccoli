//Code for QuestBoard
using Gum;
using Gum.Converters;
using Gum.DataTypes;
using Gum.GueDeriving;
using Gum.Managers;
using Gum.Wireframe;
using GumRuntime;
using RenderingLibrary.Graphics;
using SupremeBroccoli.Components.Controls;
using System.Linq;
namespace SupremeBroccoli.Screens;
[global::Gum.DataTypes.GumElement("QuestBoard")]
partial class QuestBoard : global::Gum.Forms.Controls.FrameworkElement
{
    #if UNITY_5_3_OR_NEWER && !GUM_NO_UNITY_ENGINE
    [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
    #else
    [System.Runtime.CompilerServices.ModuleInitializer]
    #endif
    public static void RegisterRuntimeType()
    {
        var template = new global::Gum.Forms.VisualTemplate((vm, createForms) =>
        {
            var visual = new global::Gum.GueDeriving.ContainerRuntime();
            var element = ObjectFinder.Self.GetRequiredElementSave("QuestBoard");
            element.SetGraphicalUiElement(visual, RenderingLibrary.SystemManagers.Default);
            if(createForms) visual.FormsControlAsObject = new QuestBoard(visual);
            visual.Width = 0;
            visual.WidthUnits = global::Gum.DataTypes.DimensionUnitType.RelativeToParent;
            visual.Height = 0;
            visual.HeightUnits = global::Gum.DataTypes.DimensionUnitType.RelativeToParent;
            return visual;
        });
        global::Gum.Forms.Controls.FrameworkElement.DefaultFormsTemplates[typeof(QuestBoard)] = template;
        ElementSaveExtensions.RegisterGueInstantiation("QuestBoard", () => 
        {
            var gue = template.CreateContent(null, true) as InteractiveGue;
            return gue;
        });
    }
    public NineSliceRuntime NineSliceInstance { get; protected set; }
    public TextRuntime BoardTitle { get; protected set; }
    public StackPanel StackPanel { get; protected set; }

    public QuestBoard(InteractiveGue visual) : base(visual)
    {
        InitializeInstancesFromVisual();
        CustomInitialize();
    }
    public QuestBoard() : base(new ContainerRuntime())
    {


        InitializeInstances();

        ApplyDefaultVariables();
        AssignParents();
        CustomInitialize();
    }
    protected virtual void InitializeInstances()
    {
        NineSliceInstance = new global::Gum.GueDeriving.NineSliceRuntime();
        NineSliceInstance.ElementSave = ObjectFinder.Self.GetStandardElement("NineSlice");
        if (NineSliceInstance.ElementSave != null) NineSliceInstance.AddStatesAndCategoriesRecursivelyToGue(NineSliceInstance.ElementSave);
        if (NineSliceInstance.ElementSave != null) NineSliceInstance.SetInitialState();
        NineSliceInstance.Name = "NineSliceInstance";
        BoardTitle = new global::Gum.GueDeriving.TextRuntime();
        BoardTitle.ElementSave = ObjectFinder.Self.GetStandardElement("Text");
        if (BoardTitle.ElementSave != null) BoardTitle.AddStatesAndCategoriesRecursivelyToGue(BoardTitle.ElementSave);
        if (BoardTitle.ElementSave != null) BoardTitle.SetInitialState();
        BoardTitle.Name = "BoardTitle";
        StackPanel = new SupremeBroccoli.Components.Controls.StackPanel();
        StackPanel.Name = "StackPanel";
    }
    protected virtual void InitializeInstancesFromVisual()
    {
        NineSliceInstance = this.Visual?.GetGraphicalUiElementByName("NineSliceInstance") as global::Gum.GueDeriving.NineSliceRuntime;
        BoardTitle = this.Visual?.GetGraphicalUiElementByName("BoardTitle") as global::Gum.GueDeriving.TextRuntime;
        StackPanel = global::Gum.Forms.GraphicalUiElementFormsExtensions.FindFormsControl<StackPanel>(this.Visual,"StackPanel");
    }
    protected virtual void AssignParents()
    {
        this.AddChild(NineSliceInstance);
        this.AddChild(BoardTitle);
        this.AddChild(StackPanel);
    }
    protected virtual void ApplyDefaultVariables()
    {
        this.Visual.Width = 0f;
        this.Visual.WidthUnits = global::Gum.DataTypes.DimensionUnitType.RelativeToParent;
        this.Visual.Height = 0f;
        this.Visual.HeightUnits = global::Gum.DataTypes.DimensionUnitType.RelativeToParent;
        this.NineSliceInstance.Height = 80f;
        this.NineSliceInstance.HeightUnits = global::Gum.DataTypes.DimensionUnitType.PercentageOfParent;
        this.NineSliceInstance.IsTilingMiddleSections = true;
        this.NineSliceInstance.SourceFileName = @"KenneyAssets\panel_brown.png";
        this.NineSliceInstance.Width = 80f;
        this.NineSliceInstance.WidthUnits = global::Gum.DataTypes.DimensionUnitType.PercentageOfParent;
        this.NineSliceInstance.X = 10f;
        this.NineSliceInstance.XUnits = global::Gum.Converters.GeneralUnitType.Percentage;
        this.NineSliceInstance.Y = 10f;
        this.NineSliceInstance.YUnits = global::Gum.Converters.GeneralUnitType.Percentage;

        this.BoardTitle.Font = @"C:\Code\supreme-broccoli\SupremeBroccoli\SupremeBroccoli\Content\Fonts\KGShadowOfTheDay.ttf";
        this.BoardTitle.FontSize = 36;
        this.BoardTitle.Height = 100f;
        ((TextRuntime)this.BoardTitle).HorizontalAlignment = global::RenderingLibrary.Graphics.HorizontalAlignment.Center;
        this.BoardTitle.Text = @"Quest Board";
        ((TextRuntime)this.BoardTitle).VerticalAlignment = global::RenderingLibrary.Graphics.VerticalAlignment.Center;
        this.BoardTitle.Width = 244f;
        this.BoardTitle.X = 50f;
        this.BoardTitle.XOrigin = global::RenderingLibrary.Graphics.HorizontalAlignment.Center;
        this.BoardTitle.XUnits = global::Gum.Converters.GeneralUnitType.Percentage;
        this.BoardTitle.Y = 10f;
        this.BoardTitle.YUnits = global::Gum.Converters.GeneralUnitType.Percentage;

        this.StackPanel.Visual.Height = 60f;
        this.StackPanel.Visual.HeightUnits = global::Gum.DataTypes.DimensionUnitType.PercentageOfParent;
        this.StackPanel.Visual.Width = 70f;
        this.StackPanel.Visual.WidthUnits = global::Gum.DataTypes.DimensionUnitType.PercentageOfParent;
        this.StackPanel.Visual.X = 15f;
        this.StackPanel.Visual.XUnits = global::Gum.Converters.GeneralUnitType.Percentage;
        this.StackPanel.Visual.Y = 20f;
        this.StackPanel.Visual.YUnits = global::Gum.Converters.GeneralUnitType.Percentage;

    }
    partial void CustomInitialize();
}
