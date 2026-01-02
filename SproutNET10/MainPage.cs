using CommunityToolkit.Maui.Markup;
using CommunityToolkit.Maui.Markup.LeftToRight;
using Microsoft.Maui.Controls.Shapes;
using static CommunityToolkit.Maui.Markup.GridRowsColumns;
using static SproutNET10.Resources.Colors.AppColors;

namespace SproutNET10;

public class MainPage : ContentPage
{
    private ContentView _activePage;
    private Label _navCalendar;
    private Label _navHome;
    private Label _navPlus;
    
    public MainPage()
    {
        Content = BuildLayout();
        // Builds the different layouts and chooses home as a starting point
        UpdateNavigation(1);
    }

    private Grid BuildLayout()
    {
        // Default active page
        _activePage = new ContentView();
        
        return new Grid
        {
            // Auto = take as much place as needed, Star = Take the rest of the place
            RowDefinitions = Rows.Define(Auto, Star, Auto),
            Children =
            {
                BuildHeader().Row(0),
                _activePage.Row(1),
                BuildNav().Row(2)
            }
        }.BackgroundColor(BgColor);
    }

    private Grid BuildHeader() => new Grid
        {
            // (1) stands for the ratio in which the space gets assigned to the columns
            ColumnDefinitions = Columns.Define(Stars(1), Stars(1)),
            //2 for border, sadly to implement border a whole new row (2px) is needed
            RowDefinitions = Rows.Define(Auto, 12),
            Children =
            {
                new Image
                    {
                        GestureRecognizers =
                        {
                            new TapGestureRecognizer() { Command = new Command(() => UpdateNavigation(1)) }
                        }
                    }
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
        Content = new Grid
        {
            Children =
            {
                new Image()
                    .Source(imageSource)
                    .Aspect(Aspect.AspectFill),

                new BoxView()
                    .BackgroundColor(BgColor)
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
    }.Margin(0, 10);

    private Grid BuildNewPlantStepOne() => new Grid
    {
        RowDefinitions = Rows.Define(80, Auto),
        Children =
        {
            BuildStepper().Row(0),
            BuildStep1Forms().Row(1)
        }
    }.Margin(15, 0);

    private Border BuildStepper() => new Border
    {
        StrokeShape = new RoundRectangle { CornerRadius = 20 },
        StrokeThickness = 0,
        Content = new Grid{
            ColumnDefinitions = Columns.Define(Stars(1), Stars(1), Stars(1), Stars(1)),
            Children =
            {
                new Border
                {
                    StrokeShape = new RoundRectangle { CornerRadius = 45 },
                    StrokeThickness = 0,
                    HeightRequest = 50,
                    WidthRequest = 50,
                    Content = new Label()
                        .Text("1")
                        .Font(family: "CBold", size: 30)
                        .TextColor(Colors.White)
                        .TextCenter()
                
                }.BackgroundColor(TitleColor)
                .Column(0),
                
                new Border
                {
                    StrokeShape = new RoundRectangle { CornerRadius = 45 }, 
                    StrokeThickness = 0, 
                    HeightRequest = 50, 
                    WidthRequest = 50, 
                    Content = new Label()
                        .Text("2")
                        .Font(family: "CBold", size: 30)
                        .TextColor(Colors.White)
                        .TextCenter()
                    
                }.BackgroundColor(InputBoxColor)
                .Column(1),
                
                new Border
                {
                    StrokeShape = new RoundRectangle { CornerRadius = 45 }, 
                    StrokeThickness = 0, 
                    HeightRequest = 50, 
                    WidthRequest = 50, 
                    Content = new Label()
                        .Text("3")
                        .Font(family: "CBold", size: 30)
                        .TextColor(Colors.White) 
                        .TextCenter()
                    
                }.BackgroundColor(InputBoxColor)
                .Column(2),
                
                new Border
                {
                    StrokeShape = new RoundRectangle { CornerRadius = 45 }, 
                    StrokeThickness = 0,
                    HeightRequest = 50, 
                    WidthRequest = 50, 
                    Content = new Label()
                        .Text("4")
                        .Font(family: "CBold", size: 30)
                        .TextColor(Colors.White) 
                        .TextCenter()
                    
                }.BackgroundColor(InputBoxColor)
                .Column(3)
            }
        }
    }.BackgroundColor(ContainerColor);

    private Border BuildStep1Forms() => new Border
    {
        StrokeShape = new RoundRectangle { CornerRadius = 20 },
        StrokeThickness = 0,
        Content = new Grid
        {
            RowDefinitions = Rows.Define(Stars(1), Stars(1), Stars(1), Stars(1), Stars(1), Stars(3)),
            Children =
            {
                new Label()
                    .Text("Name")
                    .Font(family: "ArchivoBlackRegular", size: 20)
                    .TextColor(Colors.White)
                    .Left()
                    .Row(0),
                
                new Border
                {   
                    StrokeShape = new RoundRectangle { CornerRadius = 5 },
                    StrokeThickness = 2,
                    Stroke = SuccessColor,
                    Content =  new Entry()
                        .Placeholder("Name for your plant")
                        .Font(family: "CNormal", size: 16)
                        .PlaceholderColor(ContainerColor)
                        .TextColor(Colors.White)
                        
                }.Row(1)
                .BackgroundColor(InputBoxColor),
                
                new Label()
                    .Text("Type")
                    .Font(family: "ArchivoBlackRegular", size: 20)
                    .TextColor(Colors.White)
                    .Left()
                    .Margin(new Thickness(0, 15, 0, 0))
                    .Row(2),
                
                new Border
                {   
                    StrokeShape = new RoundRectangle { CornerRadius = 5 },
                    StrokeThickness = 2,
                    Stroke = ErrorColor,
                    Content =  new Entry()
                        .Placeholder("Type of your plant")
                        .Font(family: "CNormal", size: 16)
                        .PlaceholderColor(ContainerColor)
                        .TextColor(Colors.White)
                        
                }.Row(3)
                .BackgroundColor(InputBoxColor),
                
                new Label()
                    .Text("Description")
                    .Font(family: "ArchivoBlackRegular", size: 20)
                    .TextColor(Colors.White)
                    .Left()
                    .Margin(new Thickness(0, 15, 0, 0))
                    .Row(4),
                
                new Border
                {   
                    StrokeShape = new RoundRectangle { CornerRadius = 5 },
                    StrokeThickness = 2,
                    Stroke = ErrorColor,
                    Content =  new Editor()
                        .Placeholder("More information here (about caring or special things about your plant)")
                        .Font(family: "CNormal", size: 16)
                        .PlaceholderColor(ContainerColor)
                        .TextColor(Colors.White)
                        .Height(100)
                }.Row(5)
                .BackgroundColor(InputBoxColor),
            }
        }.Margin(15, 15)
    }.BackgroundColor(ContainerColor)
    .Margin(0, 15);
    
    private Grid BuildNav()
    {
        _navCalendar = new Label
            {
                GestureRecognizers =
                {
                    new TapGestureRecognizer() { Command = new Command(() => UpdateNavigation(0)) }
                }
            }
            .Text("\uf133")
            .TextColor(ContainerColor)
            .Font(family: "FASolid", size: 30)
            .Column(0)
            .Center();

        _navHome = new Label
            {
                GestureRecognizers =
                {
                    new TapGestureRecognizer() { Command = new Command(() => UpdateNavigation(1)) }
                }
            }
            .Text("\uf015")
            .TextColor(ActiveIconColor)
            .Font(family: "FASolid", size: 30)
            .Column(1)
            .Center();

        _navPlus = new Label
            {
                GestureRecognizers =
                {
                    new TapGestureRecognizer() { Command = new Command(() => UpdateNavigation(2)) }
                }
            }
            .Text("\uf067")
            .TextColor(ContainerColor)
            .Font(family: "FASolid", size: 30)
            .Column(2)
            .Center();
        
        return new Grid
            {
                // (1) stands for the ratio in which the space gets assigned to the columns
                ColumnDefinitions = Columns.Define(Stars(1), Stars(1), Stars(1)),
                Children =
                {
                    _navCalendar.Column(0),
                    _navHome.Column(1),
                    _navPlus.Column(2)
                }
            }.Padding(15, 15);
        }
       
    
    private void UpdateNavigation(int index)
    {
        // Chooses new content based on index
        View newPage = index switch
        {
            0 => BuildNoReminder(),
            1 => BuildPlantList(),
            2 => BuildNewPlantStepOne(),
            _ => BuildPlantList() // Default
        };

        // Swaps the active page
        _activePage.Content = newPage;

        // Resets all colors
        _navCalendar.TextColor = ContainerColor;
        _navHome.TextColor = ContainerColor;
        _navPlus.TextColor = ContainerColor;
        
        // Highlights the active icon
        switch (index)
        {
            case 0: _navCalendar.TextColor = ActiveIconColor; break;
            case 1: _navHome.TextColor = ActiveIconColor; break;
            case 2: _navPlus.TextColor = ActiveIconColor; break;
        }
    }
}