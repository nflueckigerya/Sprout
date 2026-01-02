using CommunityToolkit.Maui.Markup;
using CommunityToolkit.Maui.Markup.LeftToRight;
using Microsoft.Maui.Controls.Shapes;
using static CommunityToolkit.Maui.Markup.GridRowsColumns;
using static SproutNET10.Resources.Colors.AppColors;

namespace SproutNET10;

public class MainPage : ContentPage
{
    public MainPage()
    {
        Content = BuildLayout();
    }
    
    private Grid BuildLayout() => new Grid
    {
        // Auto = take as much place as needed, Star = Take the rest of the place
        RowDefinitions = Rows.Define(Auto, Star, Auto),
        Children =
        {
            BuildHeader().Row(0),
            //BuildNoReminder.Row(1),
            BuildPlantList().Row(1),
            BuildNav().Row(2)
        }
    }.BackgroundColor(BGColor);
    
    private Grid BuildHeader() => new Grid
        {
            // (1) stands for the ratio in which the space gets assigned to the columns
            ColumnDefinitions = Columns.Define(Stars(1), Stars(1)),
            //2 for border, sadly to implement border a whole new row (2px) is needed
            RowDefinitions = Rows.Define(Auto, 12),
            Children =
            {
                new Image()
                    .Source("sprout_logo.svg")
                    .Height(40)
                    .Width(40)
                    .Column(0)
                    .Row(0)
                    .Left(),

                new Label()
                    .Text("Your plants")
                    .Font(family: "ArchivoBlackRegular", size: 24)
                    .Column(1)
                    .Row(0)
                    .Right()
                    .TextCenterVertical()
                    .TextColor(TitleColor),
                    
                new BoxView()
                    .Height(2)
                    .Margin(new Thickness(0, 10, 0, 0))
                    .Column(0)
                    .ColumnSpan(2)
                    .Row(1)
                    .BackgroundColor(ContainerColor),
            }
        }
        .Padding(15, 15);
    
    private Label BuildNoReminder() => new Label()
        .Text("No reminders available, create a new plant to make one")
        .Font(family: "CNormal", size: 20)
        .TextColor(ContainerColor)
        .Center()
        .TextCenter();
    
    private ScrollView BuildPlantList() => new ScrollView
    {
        Content = new VerticalStackLayout
        {
            Children =
            { 
                CreatePlantCard("example1", "default_plant.jpg"),
                CreatePlantCard("example2", "default_plant.jpg")
            }
        }
    };
    
    private Border CreatePlantCard(string title, string imageSource) => new Border
    {
        StrokeShape = new RoundRectangle { CornerRadius = 20 },
        StrokeThickness = 0,
        HeightRequest = 200,
        WidthRequest = 300,
        Margin = new Thickness(0, 10), // Add space between cards
        Content = new Grid
        {
            Children =
            {
                new Image()
                    .Source(imageSource)
                    .Aspect(Aspect.AspectFill),

                new BoxView()
                    .BackgroundColor(BGColor)
                    .Opacity(0.5)
                    .Height(40)
                    .Top(),

                new Label()
                    .Text(title)
                    .Font(family: "ArchivoBlackRegular", size: 20)
                    .TextColor(Colors.White)
                    .Top()
                    .Padding(0, 5)
                    .TextCenterHorizontal()
            }
        }
    };
    
    private Grid BuildNav() => new Grid
        {
            // (1) stands for the ratio in which the space gets assigned to the columns
            ColumnDefinitions = Columns.Define(Stars(1), Stars(1), Stars(1)),
            Children =
            {
                new Label()
                    .Text("\uf133")
                    .TextColor(ContainerColor)
                    .Font(family: "FASolid", size: 30)
                    .Column(0)
                    .Center(),
                    
                new Label()
                    .Text("\uf015")
                    .TextColor(ActiveIconColor)
                    .Font(family: "FASolid", size: 30)
                    .Column(1)
                    .Center(),
                    
                new Label()
                    .Text("\uf067")
                    .TextColor(ContainerColor)
                    .Font(family: "FASolid", size: 30)
                    .Column(2)
                    .Center(),
            }
        }
        .Padding(15, 15);
}