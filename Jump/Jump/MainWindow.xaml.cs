using Data;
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

        public MainWindow()
        {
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
            Idata data = new DataImplementation();
            springer = new LogicImplementation(data);
        }

        private void startButton_Click(object sender, RoutedEventArgs e)
        {
            startButton.IsEnabled = false;
            Canvas.SetLeft(balloon, currentPosition);
            Canvas.SetTop(balloon, 20);
            if (balloonTask != null)
            {
                return;
            }
            balloonTask = Task.Run(() =>
            {
                bool end = true;
                bool goBack = false;
                while (end) 
                { 
                    while (end && !goBack)
                    {
                        currentPosition -= 1;
                        synchronizationContext.Post((c) => nameBox.Text = weightBox.Text, null);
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
                        synchronizationContext.Post((c) => nameBox.Text = weightBox.Text, null);
                        synchronizationContext.Post((c) => Canvas.SetLeft(balloon, currentPosition), null);
                        if (currentPosition > maxWidth - 10)
                        {
                            goBack = false;
                        }
                        Thread.Sleep(10);
                    }
                }
                

            });
            
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
            {
                if (Jumper != null)
                {
                    return;
                }
                diverPos = currentPosition;
                Canvas.SetLeft(skydiver, diverPos);
                Canvas.SetLeft(parachuteImage, diverPos);
                Canvas.SetTop(skydiver, 30);
                skydiver.Visibility = Visibility.Visible;
                int height = 30;
                Jumper = Task.Run(() =>
                {
                    
                    while (maxheight > height)
                    {
                        if (height > maxheight - 150)
                        {
                            synchronizationContext.Post((c) => skydiver.Visibility = Visibility.Collapsed, null);
                            synchronizationContext.Post((c) => parachuteImage.Visibility = Visibility.Visible, null);
                        }
                        height += 1;
                        synchronizationContext.Post((c) => Canvas.SetTop(skydiver, height), null);
                        synchronizationContext.Post((c) => Canvas.SetTop(parachuteImage, height), null);
                        synchronizationContext.Post((c) => Canvas.SetLeft(skydiver, diverPos), null);
                        synchronizationContext.Post((c) => Canvas.SetLeft(parachuteImage, diverPos), null);
                        Thread.Sleep(10);
                    }

                });
            }
            if (e.Key == Key.A)
            {
                diverPos -= 1;
            }
            if (e.Key == Key.D)
            {
                diverPos += 1;
            }
        }
    }
}