using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace GameWPF
{
    public partial class MainWindow : Window
    {
        private readonly List<string> _originalEmojis = new List<string>()
            {
                "😊", "😊",
                "😂", "😂",
                "❤️", "❤️",
                "💕", "💕",
                "👌", "👌",
                "😘", "😘",
                "🙌", "🙌",
                "😎", "😎",
                "😒", "😒",
                "🤬", "🤬",
            };

        private readonly DispatcherTimer _timer = new DispatcherTimer();
        private int _tenthsOfSecondsElapsed;
        private int _matchesFound;

        private const int TotalPairs = 10;

        private readonly Random _random = new Random();

        TextBlock _lastTextBlockClicked;
        private bool _findeingMatch = false;

        public MainWindow()
        {
            InitializeComponent();
            InitializeTimer();

            SetUpGame();
        }
        private void InitializeTimer()
        {
            _timer.Interval += TimeSpan.FromSeconds(.1);
            _timer.Tick += Timer_Tick;
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            _tenthsOfSecondsElapsed++;
            timeTextBlock.Text = $"{_tenthsOfSecondsElapsed / 10F:0.0s}";
            if (_matchesFound == TotalPairs)
            {
                SetUpGame();
                timeTextBlock.Text += " - Play again?";
            }
        }

        private void SetUpGame()
        {
            AssignRandomEmojis();
            _timer.Start();
            _tenthsOfSecondsElapsed = 0;
            _matchesFound = 0;
        }
        private void AssignRandomEmojis()
        {
            var emojis = new List<string>(_originalEmojis);
            foreach (TextBlock textBlock in mainGrid.Children.OfType<TextBlock>())
            {
                if (textBlock.Name != "timeTextBlock")
                {
                    int index = _random.Next(emojis.Count);
                    string nextEmoji = emojis[index];

                    textBlock.Text = nextEmoji;
                    emojis.RemoveAt(index);
                }
            }
        }
        private void TextBlock_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if(!(sender is TextBlock clickedTextBlock && clickedTextBlock.Visibility == Visibility.Visible)) {
                return;
            }

            if (!_findeingMatch)
            {
                clickedTextBlock.Visibility = Visibility.Hidden;
                _lastTextBlockClicked = clickedTextBlock;
                _findeingMatch = true;
                return;
            }
            if (clickedTextBlock == _lastTextBlockClicked)
            {
                return;
            }
            else if (clickedTextBlock.Text == _lastTextBlockClicked.Text)
            {
                _matchesFound++;
                clickedTextBlock.Visibility = Visibility.Hidden;
                _matchesFound++;
            }
            else
            {
                _lastTextBlockClicked.Visibility = Visibility.Visible;
            }
            _findeingMatch = false;
        }

        private void TimeTextBlock_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {

        }
    }
}