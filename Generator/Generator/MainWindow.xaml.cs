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

namespace Generator
{
    public partial class MainWindow : Window
    {
        private List<string> quotes = new List<string>()
        {
            "Когда Стегхем говорит «Hello World», мир отвечает «Простите, сэр».",
            "Чак Норрис не спит. Он ждёт.",
            "Настоящий программист всегда ставит точку с запятой; даже в жизни.",
            "Если бы Стегхем был операционной системой, он бы не требовал обновлений.",
            "Ошибка 404: Страница не найдена. Как и совесть у некоторых разработчиков.",
            "В мире есть 10 типов людей: те, кто понимают двоичную систему, и те, кто нет.",
            "Стегхем не тестирует код. Код тестируется на прочность при встрече с Стегхемом.",
            "Настоящая брутальность - это когда твой код работает с первого раза.",
            "Если Стегхем опоздал, значит, время ошиблось.",
            "Хороший программист всегда видит лес за деревьями, а за багами - особенности реализации."
        };
        private Random random = new Random();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void NewQuoteButton_Click(object sender, RoutedEventArgs e)
        {
            int randomIndex = random.Next(quotes.Count);
            QuoteText.Text = quotes[randomIndex];
        }
    }
}