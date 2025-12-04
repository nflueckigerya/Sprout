using CommunityToolkit.Maui.Markup;

namespace SproutNET10;

public class MainPage : ContentPage
{
    private int count = 0;
    
    public MainPage()
    {
        var scrollView = new ScrollView();
        var verticalStack = new StackLayout
            {
                Spacing = 0,
                Children =
                {
                    new Label
                    {
                        Text = "Hello, World!"
                    }
                    .Font(size: 32)
                    .CenterHorizontal(),
                    
                    new Label
                    {
                        Text = "Welcome to C# Markup"
                    }
                    .Font(size: 18)
                    .CenterHorizontal(),
                    
                    new Label
                    {
                        Text = "Count: 0"
                    }
                    .Font(size: 18, bold: true)
                    .CenterHorizontal()
                    .Assign(out Label countLabel),
                    
                    new Button
                    {
                        Text = "Click Me"
                    }
                    .Font(bold: true)
                    .CenterHorizontal()
                    .Invoke(b => b.Clicked += (sender, e) =>
                    {
                        count++;
                        countLabel.Text = $"Current count: {count}";
                        
                        SemanticScreenReader.Announce(countLabel.Text);
                    }),
                    
                    new Image
                    {
                        Source = new FileImageSource
                        {
                            File = "dotnet_bot.png"
                        },
                        WidthRequest = 250,
                        HeightRequest = 300,
                    }
                    .CenterHorizontal()
                }
            }
            .Paddings(30, 30, 30, 30);
        
        scrollView.Content = verticalStack;
            
        
        Content = scrollView;
    }
}