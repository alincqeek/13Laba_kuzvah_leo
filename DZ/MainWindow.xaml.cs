using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DZ
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private Random random = new Random();

        string[] citati = new string[]
{
    
    "Боль — это временно. Гордость — навсегда.",
    "Не мечтай — делай. Не обещай — докажи.",
    "Ты не проиграл, пока не сдался.",
    "Страх — это всего лишь препятствие на пути к цели.",
    "Боль — это слабость, покидающая тело.",
    "Падения делают нас сильнее, а подъемы — мудрее.",
    "Успех — это 10% таланта и 90% упорства.",
    "Не бойся быть медленным. Бойся быть стоящим на месте.",
    "Сила приходит не от физических возможностей, а от несгибаемой воли.",
    "Если не готов идти до конца, не начинай и первого шага."
};
        
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            int randomIndex = random.Next(citati.Length);
            Nadpis.Content = citati[randomIndex];
        }
    }
}