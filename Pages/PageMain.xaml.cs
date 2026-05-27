using Shoes_shop.Database; // ConnectOdb не нужен здесь; FrameOdb для навигации
using System; // Базовые типы
using System.Collections.Generic; // Шаблон
using System.Linq; // Шаблон
using System.Text; // Шаблон
using System.Threading.Tasks; // Шаблон
using System.Windows; // Page, Visibility, RoutedEventArgs
using System.Windows.Controls; // Элементы UI
using System.Windows.Data; // Шаблон
using System.Windows.Documents; // Шаблон
using System.Windows.Input; // Шаблон
using System.Windows.Media; // Шаблон
using System.Windows.Media.Imaging; // Шаблон
using System.Windows.Navigation; // Шаблон
using System.Windows.Shapes; // Шаблон

namespace Shoes_shop.Pages
{
    /// <summary>
    /// Логика взаимодействия для PageMain.xaml
    /// </summary>
    public partial class PageMain : Page // Главное меню после входа
    {
        public PageMain() // Конструктор
        {
            InitializeComponent(); // Загружает кнопки «Товары», «Заказы», «Выход» и поле имени пользователя
            LoadUserInfo(); // Подставляет ФИО и показывает кнопку заказов для менеджера/админа
        }

        private void LoadUserInfo() // Настройка интерфейса в зависимости от роли
        {
            if (LoginWindow.CurrentUser != null) // Если вошёл не гость
            {
                TbUserName.Text = $"{LoginWindow.CurrentUser.LastName} {LoginWindow.CurrentUser.FirstName} {LoginWindow.CurrentUser.MiddleName}"; // ФИО в текстовом блоке

                var role = LoginWindow.CurrentUser.UserRoles.RoleName.ToLower(); // Название роли в нижнем регистре для сравнения
                if (role == "менеджер" || role == "администратор") // Роли с доступом к заказам
                {
                    BtnOrders.Visibility = Visibility.Visible; // Показываем кнопку «Заказы»
                }
            }
        }

        private void BtnProducts_Click(object sender, RoutedEventArgs e) // Кнопка «Товары»
        {
            FrameOdb.frameMain.Navigate(new PageProduct()); // Открываем каталог товаров
        }

        private void BtnOrders_Click(object sender, RoutedEventArgs e) // Кнопка «Заказы» (видна менеджеру и админу)
        {
            FrameOdb.frameMain.Navigate(new PageOrders()); // Список заказов
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e) // Кнопка «Выход»
        {
            LoginWindow.CurrentUser = null; // Сброс сессии
            FrameOdb.frameMain.Navigate(new LoginWindow()); // Возврат на экран входа
        }
    }
}
