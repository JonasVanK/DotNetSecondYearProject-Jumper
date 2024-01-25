using Data;
using Global;
using Logic;
using System.ComponentModel;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Jump
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ISpringer springer;
        public int currentPosition;
        public int maxheight;
        public int maxWidth;
        public int diverPos;
        public Task balloonTask;
        public Task Jumper;
        private readonly SynchronizationContext synchronizationContext;
        private CancellationTokenSource cancellationTokenSource;
        private bool ready;

        public MainWindow()
        {
            Idata data = new DataImplementation();
            springer = new LogicImplementation(data);
            ready = false;
            cancellationTokenSource = new CancellationTokenSource();
            synchronizationContext = SynchronizationContext.Current!;
            InitializeComponent();
            string relativePath = "../../../resources/balloon.jpg";
            string background = "../../../resources/background.jpg";
            string diver = "../../../resources/skydive.jpg";
            string parachute = "../../../resources/parachute.png";
            string fullPath = AppDomain.CurrentDomain.BaseDirectory + relativePath;
            ImageSource image = new BitmapImage(new Uri(fullPath));
            balloon.Source = image;
            fullPath = AppDomain.CurrentDomain.BaseDirectory + background;
            image = new BitmapImage(new Uri(fullPath));
            backgroundImage.Source = image;
            fullPath = AppDomain.CurrentDomain.BaseDirectory + diver;
            image = new BitmapImage(new Uri(fullPath));
            skydiver.Source = image;
            skydiver.Visibility = Visibility.Collapsed;
            fullPath = AppDomain.CurrentDomain.BaseDirectory + parachute;
            image = new BitmapImage(new Uri(fullPath));
            parachuteImage.Source = image;
            parachuteImage.Visibility = Visibility.Collapsed;
            backgroundImage.Stretch = Stretch.UniformToFill;
            currentPosition = (int)spelContainer.Width;

            maxWidth = (int)spelContainer.Width - (int)balloon.Width;
            maxheight = (int)spelContainer.Height;
            nameBox.Text = maxheight.ToString();
            springer.HeightChange += Springer_HeightChange;
            springer.SpeedChange += Springer_SpeedChange;
            foreach (Planeet planet in Enum.GetValues(typeof(Planeet)))
            {
                planeetSelectie.Items.Add(planet);
            }
        }

        private void Springer_SpeedChange(double obj)
        {
            synchronizationContext.Post((c) => speedOmeter.Content = ("speed: " + obj).ToString(), null);
        }

        private void Springer_HeightChange(double height)
        {
            double visualHeight = (height / springer.springer.Height) * (maxheight - 100);
            synchronizationContext.Post((c) => heightOMeter.Content = ("height: " + height).ToString(), null);
            synchronizationContext.Post((c) => Canvas.SetTop(skydiver, visualHeight + 30), null);
            synchronizationContext.Post((c) => Canvas.SetTop(parachuteImage, visualHeight + 30), null);
            synchronizationContext.Post((c) => Canvas.SetLeft(skydiver, diverPos), null);
            synchronizationContext.Post((c) => Canvas.SetLeft(parachuteImage, diverPos), null);
        }

        private void startButton_Click(object sender, RoutedEventArgs e)
        {
            ready = true;
            startButton.IsEnabled = false;
            Canvas.SetLeft(balloon, currentPosition);
            Canvas.SetTop(balloon, 20);
            if (balloonTask != null)
            {
                return;
            }
            var token = cancellationTokenSource.Token;
            Springer spr = new Springer();
            spr.Weight = 70;
            spr.Height = 2000;
            spr.Open = false;
                
            springer.springer = spr;
            springer.Acceleration = 9.81;
            if ((Planeet)planeetSelectie.SelectedItem == Planeet.MOON)
            {
                springer.Acceleration = 1.625;
            } 
            else if ((Planeet)planeetSelectie.SelectedItem == Planeet.MERCURY)
            {
                springer.Acceleration = 3.7;
            } 
            else if ((Planeet)planeetSelectie.SelectedItem == Planeet.JUPITER)
            {
                springer.Acceleration = 24.79;
            }
            else if ((Planeet)planeetSelectie.SelectedItem == Planeet.NEPTUNE)
            {
                springer.Acceleration = 11.15;
            }
            else if ((Planeet)planeetSelectie.SelectedItem == Planeet.MARS)
            {
                springer.Acceleration = 3.71;
            }
            else if ((Planeet)planeetSelectie.SelectedItem == Planeet.SATURN)
            {
                springer.Acceleration = 10.44;
            }
            else if ((Planeet)planeetSelectie.SelectedItem == Planeet.URANUS)
            {
                springer.Acceleration = 8.69;
            }
            else if ((Planeet)planeetSelectie.SelectedItem == Planeet.VENUS)
            {
                springer.Acceleration = 8.87;
            }
            springer.FormulaTerminalVelocity();
            balloonTask = Task.Run(() =>
            {
                bool end = true;
                bool goBack = false;
                
                while (!token.IsCancellationRequested) 
                { 
                    while (end && !goBack)
                    {
                        currentPosition -= 1;
                        synchronizationContext.Post((c) => Canvas.SetLeft(balloon, currentPosition), null);
                        if (currentPosition < 0)
                        {
                            goBack = true;
                        }
                        Thread.Sleep(10);
                    }
                    while (end && goBack)
                    {
                        currentPosition += 1;
                        synchronizationContext.Post((c) => Canvas.SetLeft(balloon, currentPosition), null);
                        if (currentPosition > maxWidth - 10)
                        {
                            goBack = false;
                        }
                        Thread.Sleep(10);
                    }
                }
                

            }, token);
            
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.A)
            {
                diverPos -= 1;
            }
            if (e.Key == Key.D)
            {
                diverPos += 1;
            }
            if (e.Key == Key.Enter)
            {
                hourBox.Text = "hallo";
                springer.springer.Open = true;
                springer.FormulaTerminalVelocity();
                parachuteImage.Visibility = Visibility.Visible;
                skydiver.Visibility = Visibility.Collapsed;
            }
            if (e.Key == Key.Space)
            {
                if (Jumper != null || !ready)
                {
                    return;
                }
                diverPos = currentPosition;
                Canvas.SetLeft(skydiver, diverPos);
                Canvas.SetLeft(parachuteImage, diverPos);
                Canvas.SetTop(skydiver, 30);
                skydiver.Visibility = Visibility.Visible;
                int height = 30;
                var token = cancellationTokenSource.Token;
                Jumper = Task.Run(() =>
                {
                    int count = 0;
                    while (!token.IsCancellationRequested)
                    {
                        count++;
                        //synchronizationContext.Post((c) => nameBox.Text = count.ToString(), null);

                        springer.Fall();
                        //if (height > maxheight - 150)
                        //{
                        //    synchronizationContext.Post((c) => skydiver.Visibility = Visibility.Collapsed, null);
                        //    synchronizationContext.Post((c) => parachuteImage.Visibility = Visibility.Visible, null);
                        //}
                        //height += 1;
                        //synchronizationContext.Post((c) => Canvas.SetTop(skydiver, height), null);
                        //synchronizationContext.Post((c) => Canvas.SetTop(parachuteImage, height), null);
                        //synchronizationContext.Post((c) => Canvas.SetLeft(skydiver, diverPos), null);
                        //synchronizationContext.Post((c) => Canvas.SetLeft(parachuteImage, diverPos), null);
                        Thread.Sleep(10);
                    }

                }, token);
            }
            
        }
    }
}