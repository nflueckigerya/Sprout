using CommunityToolkit.Maui.Markup;
using CommunityToolkit.Maui.Markup.LeftToRight;
using Microsoft.Maui.Controls.Shapes;
using static CommunityToolkit.Maui.Markup.GridRowsColumns;
using static SproutNET10.Resources.Colors.AppColors;

namespace SproutNET10;

public class MainPage : ContentPage
{
    // Variables with underscore are for the whole class and variables without it ar possibly only available in the current method
    private ContentView _activePage = null!; // Tell the compiler not to worry that this is null at first
    private Label _navCalendar = null!;
    private Label _navHome = null!;
    private Label _navPlus = null!;

    private ContentView _activeStep = null!;
    private int _stepIndex;
    
    private Border _step1Nav = null!;
    private string _plantName = null!;
    private string _plantType = null!;
    private string _plantDescription = null!;
    
    private Border _step2Nav = null!;
    private string _previewImage = "default_plant.jpg";
    
    private Border _step3Nav = null!;
    private DateTime _selectedDate = DateTime.Today;
    private int _plantReminderInterval;
   
    private Border _step4Nav = null!;
    
    private Border[] _stepsArray = null!;
    private Border _buttonContinue = null!;
    private Border _buttonBack = null!;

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
                    .Text("Your plants", TitleColor)
                    .Font(family: "ArchivoBlackRegular", size: 24)
                    .Column(1)
                    .Row(0)
                    .Right()
                    .TextCenterVertical(),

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
        .Text("No reminders available, create a new plant to make one", ContainerColor)
        .Font(family: "CNormal", size: 20)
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
        StrokeShape = new RoundRectangle { CornerRadius = 10 },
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
                    .Text(title, Colors.White)
                    .Font(family: "ArchivoBlackRegular", size: 20)
                    .Top()
                    .Padding(0, 5)
                    .TextCenterHorizontal()
            }
        }
    }.Margin(0, 10);

    private Grid BuildNewPlant()
    {
        _stepIndex = 0;
        _activeStep = new ContentView();

        // Need to build the stepper first so the list with the steps is created before we call updateStepper
        var prebuildStepper = BuildStepper();

        UpdateStepper(0);

        return new Grid
        {
            RowDefinitions = Rows.Define(80, Auto, 80),
            Children =
            {
                prebuildStepper.Row(0),
                _activeStep.Row(1),
                BuildFormControl().Row(2)
            }
        }.Margin(15, 0);
    }


    private Border BuildStepper()
    {
        _step1Nav = new Border
        {
            StrokeShape = new RoundRectangle { CornerRadius = 45 },
            StrokeThickness = 0,
            HeightRequest = 50,
            WidthRequest = 50,
            Content = new Label()
                .Text("1", Colors.White)
                .Font(family: "CBold", size: 30)
                .TextCenter()
        }.BackgroundColor(TitleColor);

        _step2Nav = new Border
        {
            StrokeShape = new RoundRectangle { CornerRadius = 45 },
            StrokeThickness = 0,
            HeightRequest = 50,
            WidthRequest = 50,
            Content = new Label()
                .Text("2", Colors.White)
                .Font(family: "CBold", size: 30)
                .TextCenter()
        }.BackgroundColor(InputBoxColor);

        _step3Nav = new Border
        {
            StrokeShape = new RoundRectangle { CornerRadius = 45 },
            StrokeThickness = 0,
            HeightRequest = 50,
            WidthRequest = 50,
            Content = new Label()
                .Text("3", Colors.White)
                .Font(family: "CBold", size: 30)
                .TextCenter()
        }.BackgroundColor(InputBoxColor);

        _step4Nav = new Border
        {
            StrokeShape = new RoundRectangle { CornerRadius = 45 },
            StrokeThickness = 0,
            HeightRequest = 50,
            WidthRequest = 50,
            Content = new Label()
                .Text("4", Colors.White)
                .Font(family: "CBold", size: 30)
                .TextCenter()
        }.BackgroundColor(InputBoxColor);

        _stepsArray = [_step1Nav, _step2Nav, _step3Nav, _step4Nav];

        return new Border
        {
            StrokeShape = new RoundRectangle { CornerRadius = 10 },
            StrokeThickness = 0,
            Content = new Grid
            {
                ColumnDefinitions = Columns.Define(Stars(1), Stars(1), Stars(1), Stars(1)),
                Children =
                {
                    _step1Nav.Column(0),
                    _step2Nav.Column(1),
                    _step3Nav.Column(2),
                    _step4Nav.Column(3)
                }
            }
        }.BackgroundColor(ContainerColor);
    }


    private Border BuildStep1Forms() => new Border
        {
            StrokeShape = new RoundRectangle { CornerRadius = 10 },
            StrokeThickness = 0,
            Content = new Grid
            {
                RowDefinitions = Rows.Define(Stars(1), Stars(1), Stars(1), Stars(1), Stars(1), Stars(3)),
                Children =
                {
                    new Label()
                        .Text("Name", Colors.White)
                        .Font(family: "ArchivoBlackRegular", size: 20)
                        .Left()
                        .Row(0),

                    new Border
                        {
                            StrokeShape = new RoundRectangle { CornerRadius = 5 },
                            StrokeThickness = 2,
                            Stroke = SuccessColor,
                            Content = new Entry()
                                .Text(_plantName, Colors.White)
                                .Placeholder("Name for your plant", ContainerColor)
                                .Font(family: "CNormal", size: 16)
                                .Invoke(en => en.TextChanged += (s, e) => _plantName = e.NewTextValue)
                        }.Row(1)
                        .BackgroundColor(InputBoxColor),

                    new Label()
                        .Text("Type", Colors.White)
                        .Font(family: "ArchivoBlackRegular", size: 20)
                        .Left()
                        .Margin(new Thickness(0, 15, 0, 0))
                        .Row(2),

                    new Border
                        {
                            StrokeShape = new RoundRectangle { CornerRadius = 5 },
                            StrokeThickness = 2,
                            Stroke = ErrorColor,
                            Content = new Entry()
                                .Text(_plantType, Colors.White)
                                .Placeholder("Type of your plant", ContainerColor)
                                .Font(family: "CNormal", size: 16)
                                .Invoke(en => en.TextChanged += (s, e) => _plantType = e.NewTextValue)
                        }.Row(3)
                        .BackgroundColor(InputBoxColor),

                    new Label()
                        .Text("Description", Colors.White)
                        .Font(family: "ArchivoBlackRegular", size: 20)
                        .Left()
                        .Margin(new Thickness(0, 15, 0, 0))
                        .Row(4),

                    new Border
                        {
                            StrokeShape = new RoundRectangle { CornerRadius = 5 },
                            StrokeThickness = 2,
                            Stroke = ErrorColor,
                            Content = new Editor()
                                .Text(_plantDescription, Colors.White)
                                .Placeholder("More information here (about caring or special things about your plant)", ContainerColor)
                                .Font(family: "CNormal", size: 16)
                                .Height(100)
                                .Invoke(en => en.TextChanged += (s, e) => _plantDescription = e.NewTextValue)
                        }.Row(5)
                        .BackgroundColor(InputBoxColor),
                }
            }.Margin(15, 15)
        }.BackgroundColor(ContainerColor)
        .Margin(new Thickness(0, 15, 0, 5));

    private Border BuildStep2Forms()
    {
        return new Border
            {
                StrokeShape = new RoundRectangle { CornerRadius = 10 },
                StrokeThickness = 0,
                Content = new Grid
                {
                    RowDefinitions = Rows.Define(Stars(1), Stars(1), Stars(1)),
                    Children =
                    {
                        new Border
                            {
                                StrokeShape = new RoundRectangle { CornerRadius = 5 },
                                StrokeThickness = 0,
                                HeightRequest = 200,
                                GestureRecognizers =
                                {
                                    new TapGestureRecognizer { Command =  new Command(async () =>
                                    {
                                        string? path = await PickPhotoAsync();
                                        if (path != null)
                                        {
                                            _previewImage = path;
                                            // Reload to show the chosen image
                                            UpdateStepper(0);
                                        }
                                    }) }
                                },
                                Content = new Grid
                                {
                                    RowDefinitions = Rows.Define(Stars(1), Stars(1)),
                                    Children =
                                    {
                                        new Label()
                                            .Text("\uf030", ContainerColor)
                                            .Font(family: "FASolid", size: 60)
                                            .Row(0)
                                            .Bottom()
                                            .CenterHorizontal(),

                                        new Label()
                                            .Text("Click here to upload a photo. If you dont then a placeholder wil be used instead", ContainerColor)
                                            .Font(family: "CNormal", size: 20)
                                            .Row(1)
                                            .TextTop()
                                            .TextCenterHorizontal()
                                    }
                                }
                            }.Margin(15, 15)
                            .BackgroundColor(InputBoxColor)
                            .Row(0),

                        new Label()
                            .Text("Preview", Colors.White)
                            .Font(family: "ArchivoBlackRegular", size: 20)
                            .Left()
                            .Margin(new Thickness(15, 0, 0, 0))
                            .Row(1),

                        new Border
                            {
                                StrokeShape = new RoundRectangle { CornerRadius = 5 },
                                StrokeThickness = 0,
                                HeightRequest = 250,
                                Content = CreatePlantCard(_plantName ?? "Groot", _previewImage)
                            }.Row(2)
                            .BackgroundColor(InputBoxColor)
                            .Margin(new Thickness(15, 0, 15, 15))
                    }
                }
            }.BackgroundColor(ContainerColor)
            .Margin(new Thickness(0, 15, 0, 5));
    }
    
    private Border BuildStep3Forms() => new Border
        {
            StrokeShape = new RoundRectangle { CornerRadius = 10 },
            StrokeThickness = 0,
            Content = new Grid
            {
                RowDefinitions = Rows.Define(Stars(1), Stars(1), Stars(1), Stars(1)),
                Children =
                {
                    new Label()
                        .Text("Day of first Reminder", Colors.White)
                        .Font(family: "ArchivoBlackRegular", size: 20)
                        .Left()
                        .Row(0),

                    new Border
                        {
                            StrokeShape = new RoundRectangle { CornerRadius = 5 },
                            StrokeThickness = 0,
                            Content = new Grid
                            {
                                ColumnDefinitions = Columns.Define(Auto, Stars(1)),
                                Children = {
                                    new Label()
                                        .Text("\uf133", Colors.White)
                                        .Font(family: "FASolid", size: 20)
                                        .Column(0)
                                        .Center()
                                        .Margin(5, 0),
                                    
                                    new DatePicker
                                    {
                                        // MM = months, mm = minutes
                                        Format = "dd/MM/yyyy",
                                        MinimumDate = DateTime.Today,
                                        MaximumDate = DateTime.Today.AddMonths(1),
                                        CharacterSpacing = 1.5,
                                        Date = _selectedDate
                                    }.TextColor(Colors.White)
                                    .Column(1)
                                    .FillHorizontal()
                                    .CenterVertical()
                                    .Invoke(p => p.DateSelected += (s, e) => _selectedDate = e.NewDate ?? DateTime.Today)
                                    // Invoke allows you to attach an event to an object during the creation process
                                    // DateSelected is a builtin event that triggers every time after the user selected a new date
                                    // s = sender, e = event args (new and old date)
                                    // ?? here for null safety
                                }
                            }
                        }.Row(1)
                        .BackgroundColor(InputBoxColor),

                    new Label()
                        .Text("Interval", Colors.White)
                        .Font(family: "ArchivoBlackRegular", size: 20)
                        .Left()
                        .Margin(new Thickness(0, 15, 0, 0))
                        .Row(2),

                    new Border
                        {
                            StrokeShape = new RoundRectangle { CornerRadius = 5 },
                            StrokeThickness = 2,
                            Stroke = ErrorColor,
                            Content = new Entry()
                                .Text(_plantReminderInterval == 0 ? "" : _plantReminderInterval.ToString(), Colors.White)
                                .Placeholder("Amount of days later for reminder", ContainerColor)
                                .Font(family: "CNormal", size: 16)
                                .Invoke(en => en.TextChanged += (s, e) => 
                                {
                                    // Try to parse the text. If it's a number, update our variable.
                                    if (int.TryParse(e.NewTextValue, out int result))
                                    {
                                        _plantReminderInterval = result;
                                    }
                                    else 
                                    {
                                        // If the user deletes everything (empty string), set it to 0
                                        _plantReminderInterval = 0;
                                    }
                                })
                        }.Row(3)
                        .BackgroundColor(InputBoxColor)
                }
            }.Margin(15, 15)
        }.BackgroundColor(ContainerColor)
        .Margin(new Thickness(0, 15, 0, 5));
    
    private Border BuildStep4Forms()
    {
        return new Border
            {
                StrokeShape = new RoundRectangle { CornerRadius = 10 },
                StrokeThickness = 0,
                Content = new Border
                            {
                                StrokeShape = new RoundRectangle { CornerRadius = 5 },
                                StrokeThickness = 0,
                                Content = new Grid
                                {
                                    RowDefinitions = Rows.Define(Stars(1), Stars(1), Stars(1), Stars(1), Stars(1), Stars(1), Stars(1), Stars(1), Stars(1)),
                                    Children =
                                    {
                                        CreatePlantCard(_plantName ?? "Groot", _previewImage)
                                            .Row(0)
                                            .Margin(new Thickness(0, 25, 0, 0)),
                                        
                                        new Label()
                                            .Text("Type", Colors.White)
                                            .Font(family: "ArchivoBlackRegular", size: 20)
                                            .Left()
                                            .Margin(new Thickness(25, 0, 0, 0))
                                            .Row(1),
                                        
                                        new Label()
                                            .Text(_plantType, Colors.White)
                                            .Font(family: "CNormal", size: 20)
                                            .Left()
                                            .Margin(new Thickness(25, 0, 0, 0))
                                            .Row(2),
                                        
                                        new Label()
                                            .Text("Description", Colors.White)
                                            .Font(family: "ArchivoBlackRegular", size: 20)
                                            .Left()
                                            .Margin(new Thickness(25, 0, 0, 0))
                                            .Row(3),
                                        
                                        new Label()
                                            .Text(_plantDescription, Colors.White)
                                            .Font(family: "CNormal", size: 20)
                                            .Left()
                                            .Margin(new Thickness(25, 0, 0, 0))
                                            .Row(4),
                                        
                                        new Label()
                                            .Text("Date", Colors.White)
                                            .Font(family: "ArchivoBlackRegular", size: 20)
                                            .Left()
                                            .Margin(new Thickness(25, 0, 0, 0))
                                            .Row(5),
                                        
                                        new Label()
                                            .Text(_selectedDate.Day + "." +  _selectedDate.Month + "." + _selectedDate.Year, Colors.White)
                                            .Font(family: "CNormal", size: 20)
                                            .Left()
                                            .Margin(new Thickness(25, 0, 0, 0))
                                            .Row(6),
                                        
                                        new Label()
                                            .Text("Interval", Colors.White)
                                            .Font(family: "ArchivoBlackRegular", size: 20)
                                            .Left()
                                            .Margin(new Thickness(25, 0, 0, 0))
                                            .Row(7),
                                        
                                        new Label()
                                            .Text(_plantReminderInterval.ToString(), Colors.White)
                                            .Font(family: "CNormal", size: 20)
                                            .Left()
                                            .Margin(new Thickness(25, 0, 0, 25))
                                            .Row(8),
                                    }
                                }
                            }.BackgroundColor(InputBoxColor)
                            .Margin(15),
            }.BackgroundColor(ContainerColor)
            .Margin(new Thickness(0, 15, 0, 5));
    }

    private Grid BuildFormControl()
    {
        _buttonBack = new Border
            {
                StrokeShape = new RoundRectangle { CornerRadius = 10 },
                StrokeThickness = 0,
                HeightRequest = 60,
                Content = new Label()
                    .Text("BACK", Colors.White)
                    .Font(family: "ArchivoBlackRegular", size: 20)
                    .Center()
            }.BackgroundColor(TitleColor)
            .Column(0)
            .Margin(new Thickness(0, 0, 7.5, 0));

        // We need to do this after the button is created because of the CreateNavCommand that checks for the _button variable before it gets assigned to it
        _buttonBack.GestureRecognizers.Add(new TapGestureRecognizer
        {
            Command = CreateNavCommand(_buttonBack, -1)
        });

        _buttonContinue = new Border
            {
                StrokeShape = new RoundRectangle { CornerRadius = 10 },
                StrokeThickness = 0,
                HeightRequest = 60,
                Content = new Label()
                    .Text("CONTINUE", Colors.White)
                    .Font(family: "ArchivoBlackRegular", size: 20)
                    .Center()
            }.BackgroundColor(TitleColor)
            .Column(1)
            .Margin(new Thickness(7.5, 0, 0, 0));

        _buttonContinue.GestureRecognizers.Add(new TapGestureRecognizer
        {
            Command = CreateNavCommand(_buttonContinue, 1)
        });

        return new Grid
        {
            ColumnDefinitions = Columns.Define(Stars(1), Stars(1)),
            Children =
            {
                _buttonBack.Column(0),
                _buttonContinue.Column(1)
            }
        };
    }

    private Grid BuildNav()
    {
        _navCalendar = new Label
            {
                GestureRecognizers =
                {
                    new TapGestureRecognizer() { Command = new Command(() => UpdateNavigation(0)) }
                }
            }
            .Text("\uf133", ContainerColor)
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
            .Text("\uf015", ActiveIconColor)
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
            .Text("\uf067", ContainerColor)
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
            //How can I reach the default, I have to put something in on call
            0 => BuildNoReminder(),
            1 => BuildPlantList(),
            2 => BuildNewPlant(),
            _ => BuildPlantList() // Most certain only her for the compiler
        };

        // Swap the active page
        _activePage.Content = newPage;

        // Reset all colors
        _navCalendar.TextColor = ContainerColor;
        _navHome.TextColor = ContainerColor;
        _navPlus.TextColor = ContainerColor;

        // Highlight the active icon
        switch (index)
        {
            case 0: _navCalendar.TextColor = ActiveIconColor; break;
            case 1: _navHome.TextColor = ActiveIconColor; break;
            case 2: _navPlus.TextColor = ActiveIconColor; break;
        }
    }

    private void UpdateStepper(int direction)
    {
        // Math.Clamp sets everything to high to max and everything to low to min
        _stepIndex = Math.Clamp(_stepIndex + direction, 0, 3);

        View newStep = _stepIndex switch
        {
            0 => BuildStep1Forms(),
            1 => BuildStep2Forms(),
            2 => BuildStep3Forms(),
            3 => BuildStep4Forms(),
            _ => BuildStep1Forms() // Most certain only her for the compiler
        };

        //Swap the active step
        _activeStep.Content = newStep;

        // Reset all colors and highlight active step
        // Set color based on whether the current item matches the index
        for (var i = 0; i < _stepsArray.Length; i++)
            _stepsArray[i].BackgroundColor = (i == _stepIndex) ? TitleColor : InputBoxColor;

        if (_buttonContinue is not null && _buttonContinue.Content is Label btnLabel)
        {
            btnLabel.Text = (_stepIndex == 3) ? "SAVE" : "CONTINUE";
        }
    }

    // New is enough because it is already known that I want to return a command
    private Command CreateNavCommand(View button, int direction) => new(async () =>
    {
        try
        {
            await button.ScaleToAsync(0.95, 75);
            await button.ScaleToAsync(1, 75);
            UpdateStepper(direction);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Navigation error: {ex.Message}");
        }
    });

    private async Task<string?> PickPhotoAsync()
    {
        if (MediaPicker.Default.IsCaptureSupported)
        {
            // CapturePhotoAsync to make a photo instead
            FileResult? photo = await MediaPicker.Default.PickPhotoAsync();
            return photo?.FullPath;
        } else
        {
            return null;
        }
    }
}