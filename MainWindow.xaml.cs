using Shoes_shop.Database; // ConnectOdb и FrameOdb — подключение к БД и навигация
using Shoes_shop.Pages; // Страницы приложения (LoginWindow, PageMain и др.)
using System; // Базовые типы
using System.Collections.Generic; // Коллекции — шаблон
using System.Linq; // LINQ — шаблон
using System.Text; // Строки — шаблон
using System.Threading.Tasks; // Задачи — шаблон
using System.Windows; // Window, Application
using System.Windows.Controls; // Frame, Page
using System.Windows.Data; // Привязка данных — шаблон WPF
using System.Windows.Documents; // Документы — шаблон
using System.Windows.Input; // Ввод с клавиатуры/мыши — шаблон
using System.Windows.Media; // Кисти, цвета — шаблон
using System.Windows.Media.Imaging; // Изображения — шаблон
using System.Windows.Navigation; // Навигация — шаблон (Navigate вызывается через Frame)
using System.Windows.Shapes; // Фигуры — шаблон

namespace Shoes_shop // Главное окно приложения
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window // Частичный класс главного окна; разметка в MainWindow.xaml
    {
        public MainWindow() // Конструктор — вызывается при запуске приложения (StartupUri)
        {
            InitializeComponent(); // Загружает XAML, создаёт FrmMain и остальные элементы интерфейса
            ConnectOdb.conObj = new ShopDatabaseEntities(); // Создаёт контекст Entity Framework для работы с SQL Server
            FrameOdb.frameMain = FrmMain; // Сохраняет Frame в статическое поле — страницы смогут вызывать Navigate

            FrmMain.Navigate(new LoginWindow()); // Первый экран — окно входа (страница авторизации)
        }
    }
}
