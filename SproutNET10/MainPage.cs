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


        var header = new Grid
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
                    
                    new BoxView //sadly the toolkit doesn't allow me to set all four margins without the curly brackets
                        { 
                           Margin = new Thickness(0, 10, 0, 0), 
                        }
                        .Height(2)
                        .Margin(0, 10)
                        .Column(0)
                        .ColumnSpan(2)
                        .Row(1)
                        .BackgroundColor(ContainerColor),
                }
            }
            .BackgroundColor(BGColor)
            .Padding(15, 15);
        
        var nav = new Grid
            {
                // (1) stands for the ratio in which the space gets assigned to the columns
                ColumnDefinitions = Columns.Define(Stars(1), Stars(1), Stars(1)),
                Children =
                {
                    new Label()
                        .Text("\uf133")
                        .TextColor(ContainerColor)
                        .Font(family: "FASolid", size: 40)
                        .Column(0)
                        .Center(),
                    
                    new Label()
                        .Text("\uf015")
                        .TextColor(ActiveIconColor)
                        .Font(family: "FASolid", size: 40)
                        .Column(1)
                        .Center(),
                    
                    new Label()
                        .Text("\uf067")
                        .TextColor(ContainerColor)
                        .Font(family: "FASolid", size: 40)
                        .Column(2)
                        .Center(),
                }
            }
            .BackgroundColor(BGColor)
            .Padding(15, 15);

        var mainGrid = new Grid
        {
            // Auto = take as much place as needed, Star = Take the rest of the place
            RowDefinitions = Rows.Define(Auto, Star, Auto),
            Children =
            {
                header.Row(0),
                new Label { Text = "Here is the content" }.Row(1).Center(),
                nav.Row(2)
            }
        };
        
        Content = mainGrid;
    }
}