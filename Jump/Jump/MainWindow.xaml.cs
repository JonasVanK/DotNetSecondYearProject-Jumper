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
            ImageBrush imageBrush = new ImageBrush();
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
            balloon.Visibility = Visibility.Collapsed;
            balloon.Source = image;
            imageBrush.ImageSource = image;
            spelContainer.Background = imageBrush;
            fullPath = AppDomain.CurrentDomain.BaseDirectory + background;
            image = new BitmapImage(new Uri(fullPath));
            imageBrush.ImageSource = image;
            spelContainer.Background = imageBrush;
            fullPath = AppDomain.CurrentDomain.BaseDirectory + diver;
            image = new BitmapImage(new Uri(fullPath));
            skydiver.Source = image;
            skydiver.Visibility = Visibility.Collapsed;
            fullPath = AppDomain.CurrentDomain.BaseDirectory + parachute;
            image = new BitmapImage(new Uri(fullPath));
            parachuteImage.Source = image;
            parachuteImage.Visibility = Visibility.Collapsed;
            survived.Visibility = Visibility.Collapsed;
            exit.Visibility = Visibility.Collapsed;
            currentPosition = (int)spelContainer.Width;
            maxWidth = (int)spelContainer.Width - (int)balloon.Width;
            maxheight = (int)spelContainer.Height;
            nameBox.Text = maxheight.ToString();
            springer.HeightChange += Springer_HeightChange;
            springer.SpeedChange += Springer_SpeedChange;
            springer.HitGround += Springer_HitGround;
            springer.ParachuteToLate += Springer_ParachuteToLate;
            springer.ParachuteOnTime += Springer_ParachuteOnTime;
            springer.TimeChange += Springer_TimeChange;
            foreach (Planeet planet in Enum.GetValues(typeof(Planeet)))
            {
                planeetSelectie.Items.Add(planet);
            }
            for (int i = 0; i <= 60; i++)
            {
                if (i <= 24)
                {
                    HourBox.Items.Add(i);
                }
                MinBox.Items.Add(i);
            }
        }

        private void Springer_TimeChange(DateTime obj)
        {
            synchronizationContext.Post((c) => timestamp.Content = "time: " + (obj -springer.springer.Time).ToString(), null);
        }

        private void Springer_ParachuteOnTime()
        {
            synchronizationContext.Post((c) => survived.Content = "survived!!", null);
        }

        private void Springer_ParachuteToLate()
        {
            synchronizationContext.Post((c) => survived.Content = "you died!!", null);
        }

        private void Springer_HitGround()
        {
            synchronizationContext.Post((c) => survived.Visibility = Visibility.Visible, null);
            synchronizationContext.Post((c) => exit.Visibility = Visibility.Visible, null);
            cancellationTokenSource.Cancel();
        }

        private void Springer_SpeedChange(double obj)
        {
            synchronizationContext.Post((c) => speedOmeter.Content = ("speed: " + obj).ToString(), null);
        }

        private void Springer_HeightChange(double height)
        {
            double visualHeight = ((springer.springer.Height - height) / springer.springer.Height) * (maxheight - 100);
            synchronizationContext.Post((c) => heightOMeter.Content = ("height: " + height).ToString(), null);
            synchronizationContext.Post((c) => Canvas.SetTop(skydiver, visualHeight + 30), null);
            synchronizationContext.Post((c) => Canvas.SetTop(parachuteImage, visualHeight + 30), null);
            synchronizationContext.Post((c) => Canvas.SetLeft(skydiver, diverPos), null);
            synchronizationContext.Post((c) => Canvas.SetLeft(parachuteImage, diverPos), null);
        }

        private void startButton_Click(object sender, RoutedEventArgs e)
        {
            List<string> errors = new List<string>();
            ready = true;
            startButton.IsEnabled = false;
            Canvas.SetLeft(balloon, currentPosition);
            Canvas.SetTop(balloon, 20);
            if (balloonTask != null)
            {
                return;
            }
            Springer spr = new Springer();
            spr.Name = nameBox.Text;
            
            if (dateBox.SelectedDate != null && HourBox.SelectedItem != null && MinBox.SelectedItem != null)
            {
                DateTime? selectedDate = dateBox.SelectedDate;
                DateTime datum = new DateTime(selectedDate.Value.Year, selectedDate.Value.Month, selectedDate.Value.Day, (int)HourBox.SelectedValue, (int)MinBox.SelectedValue, 0);
                springer.Time = datum;
                spr.Time = datum;
            } else
            {
                errors.Add("incorect date");
            }
            if (double.TryParse(weightBox.Text, out _))
            {
                spr.Weight = double.Parse(weightBox.Text);
            }
            else
            {
                errors.Add("wrong weight");
            }
            if (int.TryParse(heightBox.Text, out _) && int.Parse(heightBox.Text) > 100)
            {
                spr.Height = int.Parse(heightBox.Text);
            } 
            else
            {
                errors.Add("wrong height or height has to be heigher then 100 meters");
            }
            if (errors.Count > 0)
            {
                ready = false;
                startButton.IsEnabled = true;
                return;
            }
            var token = cancellationTokenSource.Token;
            spr.Open = false; 
            springer.springer = spr;
            if (planeetSelectie.SelectedItem == null || (Planeet)planeetSelectie.SelectedItem == Planeet.EARTH)
            {
                springer.Acceleration = 9.81;
                springer.Density = 1.025;
                spr.planeet = Planeet.EARTH;
            }
            else if((Planeet)planeetSelectie.SelectedItem == Planeet.MOON)
            {
                springer.Acceleration = 1.625;
                springer.Density = 0.00000000000002;
                spr.planeet = Planeet.MOON;
            } 
            else if ((Planeet)planeetSelectie.SelectedItem == Planeet.MERCURY)
            {
                springer.Acceleration = 3.7;
                springer.Density = 0.0000000000002;
                spr.planeet = Planeet.MERCURY;
            } 
            else if ((Planeet)planeetSelectie.SelectedItem == Planeet.JUPITER)
            {
                springer.Acceleration = 24.79;
                springer.Density = 0.164;
                spr.planeet = Planeet.JUPITER;
            }
            else if ((Planeet)planeetSelectie.SelectedItem == Planeet.NEPTUNE)
            {
                springer.Density = 0.27;
                springer.Acceleration = 11.15;
                spr.planeet = Planeet.NEPTUNE;
            }
            else if ((Planeet)planeetSelectie.SelectedItem == Planeet.MARS)
            {
                springer.Acceleration = 3.71;
                springer.Density = 0.02;
                spr.planeet = Planeet.MARS;
            }
            else if ((Planeet)planeetSelectie.SelectedItem == Planeet.SATURN)
            {
                springer.Acceleration = 10.44;
                springer.Density = 0.12;
                spr.planeet = Planeet.SATURN;
            }
            else if ((Planeet)planeetSelectie.SelectedItem == Planeet.URANUS)
            {
                springer.Density = 0.43;
                springer.Acceleration = 8.69;
                spr.planeet = Planeet.URANUS;
            }
            else if ((Planeet)planeetSelectie.SelectedItem == Planeet.VENUS)
            {
                springer.Density = 67;
                springer.Acceleration = 8.87;
                spr.planeet = Planeet.VENUS;
            }
            startButton.Visibility = Visibility.Collapsed;
            balloon.Visibility = Visibility.Visible;
            nameBox.Visibility = Visibility.Collapsed;
            MinBox.Visibility = Visibility.Collapsed;
            HourBox.Visibility = Visibility.Collapsed;
            weightBox.Visibility = Visibility.Collapsed;
            heightBox.Visibility = Visibility.Collapsed;
            labelDate.Visibility = Visibility.Collapsed;
            labelHeight.Visibility = Visibility.Collapsed;
            labelWeight.Visibility = Visibility.Collapsed;
            dateBox.Visibility = Visibility.Collapsed;
            labelHour.Visibility = Visibility.Collapsed;
            labelMin.Visibility = Visibility.Collapsed;
            labelName.Visibility = Visibility.Collapsed;
            labelPlaneet.Visibility = Visibility.Collapsed;
            planeetSelectie.Visibility = Visibility.Collapsed;
            speedOmeter.Content = "speed: 0";
            heightOMeter.Content = "height: " + springer.springer.Height;
            timestamp.Content = "00:00:00";
            FinalName.Content = springer.springer.ToString();
            springer.FormulaTerminalVelocity();
            springer.AddSpringer();
            balloonTask = Task.Run(() =>
            {
                bool end = true;
                bool goBack = false;
                while (!token.IsCancellationRequested) 
                {
                    if (end && !goBack)
                    {
                        currentPosition -= 1;
                        synchronizationContext.Post((c) => Canvas.SetLeft(balloon, currentPosition), null);
                        if (currentPosition < 0)
                        {
                            goBack = true;
                        }
                        Thread.Sleep(10);
                    }
                    if (end && goBack)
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
            if (e.Key == Key.A || e.Key == Key.Left)
            {
                if (diverPos > 10)
                {
                    diverPos -= 1;
                }
                
            }
            if (e.Key == Key.D || e.Key == Key.Right)
            {
                if (maxWidth  > diverPos)
                {
                    diverPos += 1;
                }
            }
            if (e.Key == Key.Enter)
            {
                springer.springer.Open = true;
                springer.FormulaTerminalVelocity();
                parachuteImage.Visibility = Visibility.Visible;
                skydiver.Visibility = Visibility.Collapsed;
                FinalName.Content = springer.springer.ToString();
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
                TimeSpan time = new TimeSpan();
                Jumper = Task.Run(() =>
                {
                    synchronizationContext.Post((c) => Canvas.SetTop(balloon, -10), null);
                    while (!token.IsCancellationRequested)
                    {
                        if (balloonTask != null)
                        {
                            synchronizationContext.Post((c) => Canvas.SetTop(balloon, Canvas.GetTop(balloon) - .5), null);
                        }
                        
                        springer.Fall();
                        Thread.Sleep(10);
                    }

                }, token);
                springer.WriteToFile();
            }
            
        }

        private void exit_Click(object sender, RoutedEventArgs e)
        {
            cancellationTokenSource.Cancel();
            springer.Abort();
            Application.Current.Shutdown();
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            cancellationTokenSource.Cancel();
            springer.Abort();
        }
    }
}