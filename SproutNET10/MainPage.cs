using System.Runtime.InteropServices.JavaScript;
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
    private Label _navInfo = null!;
    private Label _navHome = null!;
    private Label _navPlus = null!;
    private Label _navFAQ = null!;
    
    private List<Plant> _plants = new();

    private ContentView _activeStep = null!;
    private int _stepIndex;
    
    private Border _step1Nav = null!;
    private string _plantName = string.Empty; // Must be like this for validation purpose
    private string _plantType = string.Empty;
    private string _plantDescription = string.Empty;
    
    private Border _step2Nav = null!;
    private string _previewImage = "default_plant.jpg";
    
    private Border _step3Nav = null!;
    private DateTime _selectedDate = DateTime.Today;
    private int _plantReminderInterval = 1;
    private bool _isReminderEnabled = false; 
   
    private Border _step4Nav = null!;
    
    private Border[] _stepsArray = null!;
    private Border _buttonContinue = null!;
    private Border _buttonBack = null!;
    
    private readonly Dictionary<string, string> _faqData = new()
    {
        { "How often should I water?", "Most plants prefer to dry out slightly between waterings. Check the soil moisture first!" },
        { "What is 'Indirect Light'?", "Bright light that doesn't hit the leaves directly, like near a north-facing window." },
        { "My leaves are turning yellow!", "This is usually a sign of overwatering or poor drainage. Check the roots!" },
        { "How do I add a new plant?", "Click the 'Add' button on the home screen and follow the 4-step wizard." }
    };

    private PlantValidation _validator = new();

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
            // 2 for border, sadly to implement border a whole new row (2px) is needed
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

    private View BuildInfo()
    {
        return new ScrollView 
        {
            Content = new VerticalStackLayout
            {
                Spacing = 20,
                Padding = 20,
                Children = 
                {
                    new Label()
                        .Text("Settings & Info")
                        .Font(family: "CBold", size: 28)
                        .TextColor(TitleColor)
                        .CenterHorizontal()
                        .Margin(new Thickness(0, 0, 0, 10)),
                    
                    new Border
                    {
                        StrokeShape = new RoundRectangle { CornerRadius = 15 },
                        StrokeThickness = 0,
                        BackgroundColor = ContainerColor,
                        Padding = 20,
                        Content = new VerticalStackLayout
                        {
                            Spacing = 15,
                            Children = 
                            {
                                new Label()
                                    .Text("Notification Theme")
                                    .TextColor(TitleColor)
                                    .Font(family: "CBold", size: 18),
                                
                                new RadioButton { Content = "Nature Sounds (Default)", IsChecked = true, TextColor = Colors.White, GroupName = "NotifStyle" },
                                new RadioButton { Content = "Minimalist Tones", TextColor = Colors.White, GroupName = "NotifStyle" },
                                new RadioButton { Content = "Vibrate Only", TextColor = Colors.White, GroupName = "NotifStyle" }
                            }
                        }
                    },

                        
                    new Border
                    {
                        StrokeShape = new RoundRectangle { CornerRadius = 15 },
                        StrokeThickness = 0,
                        BackgroundColor = ContainerColor,
                        Padding = 20,
                        Content = new HorizontalStackLayout
                        {
                            Spacing = 20,
                            Children = 
                            {
                                new CheckBox { IsChecked = true, Color = SuccessColor },
                                new Label()
                                    .Text("Enable Haptic Feedback")
                                    .TextColor(Colors.White)
                                    .Font(family: "CNormal", size: 16)
                                    .CenterVertical()
                            }
                        }
                    },
                    
                    new VerticalStackLayout
                    {
                        Spacing = 5,
                        HorizontalOptions = LayoutOptions.Center,
                        Children = 
                        {
                            new Label()
                                .Text("Designed for Plant Lovers")
                                .Font(size: 14)
                                .TextColor(Colors.Gray),
                            new Label()
                                .Text("Version 1.0.1")
                                .Font(size: 12)
                                .TextColor(Colors.DimGray)
                                .CenterHorizontal()
                        }
                    }.Margin(new Thickness(0, 30))
                }
            }
        };
    }

    private View BuildPlantList()
    {
        if (_plants.Count == 0)
        {
            return new Label()
                .Text("No plants available, create a new plant to start", ContainerColor)
                .Font(family: "CNormal", size: 20)
                .Center()
                .TextCenter();
        }
        
        var stack = new VerticalStackLayout 
        { 
            Spacing = 10 
        }.Padding(15);

        foreach (var plant in _plants)
        {
            stack.Children.Add(CreatePlantCard(plant.Name, plant.ImageSource));
        }

        return new ScrollView
        {
            Content = stack
        };
    }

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
                RowDefinitions = Rows.Define(Stars(1), Stars(1), Stars(1), Stars(1), Stars(1), Stars(1), Stars(1), Stars(3), Stars(1)),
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
                            Stroke = _validator.ValidatedUntilStep < 1 ? Colors.Transparent : (_validator.IsNameInvalid ? ErrorColor : SuccessColor),
                            Content = new Entry()
                                .Text(_plantName, Colors.White)
                                .Placeholder("Your plants name", ContainerColor)
                                .Font(family: "CNormal", size: 16)
                                .Invoke(en => en.TextChanged += (s, e) => _plantName = e.NewTextValue)
                        }.Row(1)
                        .BackgroundColor(InputBoxColor),

                    new Label()
                        .Text("Name is needed and has 2-25 characters", _validator.ValidatedUntilStep < 1 ? Colors.Transparent : (_validator.IsNameInvalid ? ErrorColor : Colors.Transparent))
                        .Font(family: "CNormal", size: 10)
                        .Left()
                        .Row(2),
                    
                    new Label()
                        .Text("Type", Colors.White)
                        .Font(family: "ArchivoBlackRegular", size: 20)
                        .Left()
                        .Margin(new Thickness(0, 15, 0, 0))
                        .Row(3),

                    new Border
                        {
                            StrokeShape = new RoundRectangle { CornerRadius = 5 },
                            StrokeThickness = 2,
                            Stroke = _validator.ValidatedUntilStep < 1 ? Colors.Transparent : (_validator.IsTypeInvalid ? ErrorColor : SuccessColor),
                            Content = new Entry()
                                .Text(_plantType, Colors.White)
                                .Placeholder("Your plants type", ContainerColor)
                                .Font(family: "CNormal", size: 16)
                                .Invoke(en => en.TextChanged += (s, e) => _plantType = e.NewTextValue)
                        }.Row(4)
                        .BackgroundColor(InputBoxColor),
                    
                    new Label()
                        .Text("Type is needed and has 2-25 characters", _validator.ValidatedUntilStep < 1 ? Colors.Transparent : (_validator.IsTypeInvalid ? ErrorColor : Colors.Transparent))
                        .Font(family: "CNormal", size: 10)
                        .Left()
                        .Row(5),

                    new Label()
                        .Text("Description", Colors.White)
                        .Font(family: "ArchivoBlackRegular", size: 20)
                        .Left()
                        .Margin(new Thickness(0, 15, 0, 0))
                        .Row(6),

                    new Border
                        {
                            StrokeShape = new RoundRectangle { CornerRadius = 5 },
                            StrokeThickness = 2,
                            Stroke = _validator.ValidatedUntilStep < 1 ? Colors.Transparent : (_validator.IsDescriptionInvalid ? ErrorColor : SuccessColor),
                            Content = new Editor()
                                .Text(_plantDescription, Colors.White)
                                .Placeholder("More information here (about caring or special things about your plant)", ContainerColor)
                                .Font(family: "CNormal", size: 16)
                                .Height(100)
                                .Invoke(en => en.TextChanged += (s, e) => _plantDescription = e.NewTextValue)
                        }.Row(7)
                        .BackgroundColor(InputBoxColor),
                    
                    new Label()
                        .Text("Description can't be longer than 100 characters", _validator.ValidatedUntilStep < 1 ? Colors.Transparent : (_validator.IsDescriptionInvalid ? ErrorColor : Colors.Transparent))
                        .Font(family: "CNormal", size: 10)
                        .Left()
                        .Row(8)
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
                RowDefinitions = Rows.Define(Stars(1), Stars(1), Stars(1), Stars(1),  Stars(1)),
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
                            Stroke = _validator.ValidatedUntilStep < 3 ? Colors.Transparent : (_validator.IsIntervalInvalid ? ErrorColor : SuccessColor),
                            Padding = new Thickness(15, 10), // Give the slider some breathing room inside the box
                            Content = new Grid
                            {
                                RowDefinitions = Rows.Define(Auto, Auto),
                                Children = 
                                {
                                    new Label()
                                        .Text($"Every {_plantReminderInterval} days")
                                        .Font(family: "CBold", size: 16)
                                        .TextColor(Colors.White)
                                        .CenterHorizontal()
                                        .Row(0),
                                    
                                    new Slider
                                        {
                                            Minimum = 1,
                                            Maximum = 31,
                                            Value = _plantReminderInterval == 0 ? 7 : _plantReminderInterval,
                                            MinimumTrackColor = SuccessColor,
                                            MaximumTrackColor = ContainerColor,
                                            ThumbColor = TitleColor
                                        }
                                        .Row(1)
                                        .Invoke(s => s.ValueChanged += (sender, e) => 
                                        {
                                            int newValue = (int)Math.Round(e.NewValue);
                                            if (newValue != _plantReminderInterval)
                                            {
                                                _plantReminderInterval = newValue;
                                                UpdateStepper(0); // Refresh to update the Label above
                                            }
                                        })
                                }
                            }
                        }.Row(3)
                        .BackgroundColor(InputBoxColor),
                    
                    new HorizontalStackLayout
                        {
                            Spacing = 10,
                            Children = 
                            {
                                new CheckBox
                                    {
                                        IsChecked = _isReminderEnabled,
                                        Color = SuccessColor
                                    }
                                    .Invoke(cb => cb.CheckedChanged += (s, e) => _isReminderEnabled = e.Value),

                                new Label()
                                .Text("Enable watering reminders", Colors.White)
                                .TextColor(_validator.IsConsentInvalid ? ErrorColor : Colors.White)
                                .Font(family: "CNormal", size: 16)
                                .CenterVertical()
                            }
                        }.Row(4)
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
                                            .Text("Reminder", Colors.White)
                                            .Font(family: "ArchivoBlackRegular", size: 20)
                                            .Left()
                                            .Margin(new Thickness(25, 0, 0, 0))
                                            .Row(7),
                                        
                                        new Label()
                                            .Text("Every " + _plantReminderInterval.ToString() + " days", Colors.White)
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
    
    private View BuildFAQ()
    {
        var answerLabel = new Label()
            .Text("Select a question above to see the answer.")
            .TextColor(Colors.LightGray)
            .Font(family: "CItalic", size: 16)
            .Center();

        var faqPicker = new Picker
        {
            Title = "Choose a question...",
            TitleColor = Colors.Gray,
            TextColor = TitleColor,
            ItemsSource = _faqData.Keys.ToList(),
            FontFamily = "CBold"
        };
        
        faqPicker.SelectedIndexChanged += (s, e) =>
        {
            if (faqPicker.SelectedIndex != -1)
            {
                string selectedQuestion = faqPicker.Items[faqPicker.SelectedIndex];
                answerLabel.Text = _faqData[selectedQuestion];
                answerLabel.TextColor = Colors.White;
                answerLabel.FontAttributes = FontAttributes.None;
            }
        };

        return new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Spacing = 20,
                Padding = 25,
                Children = 
                {
                    new Label()
                        .Text("Common Questions")
                        .Font(family: "CBold", size: 28)
                        .TextColor(TitleColor)
                        .CenterHorizontal(),
                    
                    new Border
                    {
                        StrokeShape = new RoundRectangle { CornerRadius = 15 },
                        BackgroundColor = InputBoxColor,
                        Padding = 10,
                        Content = faqPicker
                    },
                    
                    new Border
                    {
                        StrokeShape = new RoundRectangle { CornerRadius = 15 },
                        StrokeThickness = 2,
                        Stroke = ContainerColor,
                        BackgroundColor = Colors.Transparent,
                        Padding = 20,
                        Content = answerLabel
                    }.Margin(new Thickness(0, 10))
                }
            }
        };
    }

    private Grid BuildNav()
    {
        _navInfo = new Label
            {
                GestureRecognizers =
                {
                    new TapGestureRecognizer() { Command = new Command(() => UpdateNavigation(0)) }
                }
            }
            .Text("\uf129", ContainerColor)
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
        
        _navFAQ = new Label
            {
                GestureRecognizers =
                {
                    new TapGestureRecognizer() { Command = new Command(() => UpdateNavigation(3)) }
                }
            }
            .Text("\uf059", ContainerColor)
            .Font(family: "FASolid", size: 30)
            .Column(2)
            .Center();

        return new Grid
        {
            // (1) stands for the ratio in which the space gets assigned to the columns
            ColumnDefinitions = Columns.Define(Stars(1), Stars(1), Stars(1), Stars(1)),
            Children =
            {
                _navInfo.Column(0),
                _navHome.Column(1),
                _navPlus.Column(2),
                _navFAQ.Column(3)
            }
        }.Padding(15, 15);
    }


    private void UpdateNavigation(int index)
    {
        // Chooses new content based on index
        View newPage = index switch
        {
            //How can I reach the default, I have to put something in on call
            0 => BuildInfo(),
            1 => BuildPlantList(),
            2 => BuildNewPlant(),
            3 => BuildFAQ(),
            _ => BuildPlantList() // Most certain only her for the compiler
        };

        // Swap the active page
        _activePage.Content = newPage;

        // Reset all colors
        _navInfo.TextColor = ContainerColor;
        _navHome.TextColor = ContainerColor;
        _navPlus.TextColor = ContainerColor;
        _navFAQ.TextColor = ContainerColor;

        // Highlight the active icon
        switch (index)
        {
            case 0: _navInfo.TextColor = ActiveIconColor; break;
            case 1: _navHome.TextColor = ActiveIconColor; break;
            case 2: _navPlus.TextColor = ActiveIconColor; break;
            case 3: _navFAQ.TextColor = ActiveIconColor; break;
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
            
            // BACK on first step -> directly to home
            if (_stepIndex == 0 && direction < 0)
            {
                UpdateNavigation(1);
                return;
            }

            // If going FORWARD, we must validate first
            if (direction > 0)
            {
                bool isValid = _validator.ValidateStep(_stepIndex + 1, _plantName, _plantType, _plantDescription, _plantReminderInterval, _isReminderEnabled);
            
                if (!isValid)
                {
                    // Validation failed, refresh the current view to show red borders
                    UpdateStepper(0); 
                    return;
                }
            }

            // SAVE
            if (_stepIndex == 3 && direction > 0)
            {
                var newPlant = new Plant
                {
                    Name = _plantName,
                    Type = _plantType,
                    Description = _plantDescription,
                    ImageSource = _previewImage,
                    ReminderDate = _selectedDate,
                    Interval = _plantReminderInterval,
                    RemindersEnabled = _isReminderEnabled
                };
                
                _plants.Add(newPlant);
                
                _plantName = string.Empty;
                _plantType = string.Empty;
                _plantDescription = string.Empty;
                
                _previewImage = "default_plant.jpg";

                _selectedDate = DateTime.Today;
                _plantReminderInterval = 1;
                
                _validator.Reset();
                
                // Logic for SAVE
                // Database safe possible here
                UpdateNavigation(1); // Go back to home
            }
            else
            {
                UpdateStepper(direction);
            }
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