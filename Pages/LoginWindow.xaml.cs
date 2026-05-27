using Shoes_shop.Database; // ConnectOdb, FrameOdb, Users — доступ к БД и навигация
using System; // Базовые типы
using System.Collections.Generic; // Коллекции — шаблон
using System.Linq; // FirstOrDefault для поиска пользователя
using System.Text; // Строки — шаблон
using System.Threading.Tasks; // Задачи — шаблон
using System.Windows; // Page, MessageBox, RoutedEventArgs
using System.Windows.Controls; // TextBox, PasswordBox, TextChangedEventArgs
using System.Windows.Data; // Привязка — шаблон
using System.Windows.Documents; // Документы — шаблон
using System.Windows.Input; // Ввод — шаблон
using System.Windows.Media; // Оформление — шаблон
using System.Windows.Media.Imaging; // Картинки — шаблон
using System.Windows.Navigation; // Навигация — шаблон
using System.Windows.Shapes; // Фигуры — шаблон

namespace Shoes_shop.Pages // Страницы приложения
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Page // Страница входа в систему
    {
        public static Users CurrentUser { get; set; } // Текущий авторизованный пользователь; null — гость

        public LoginWindow() // Конструктор страницы
        {
            InitializeComponent(); // Создаёт кнопки TbLogin, PbPassword и привязывает обработчики из XAML
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e) // Обработчик кнопки «Войти»
        {
            var user = ConnectOdb.conObj.Users // Таблица пользователей в БД
                .FirstOrDefault(u => u.Login == TbLogin.Text && u.PasswordHash == PbPassword.Password); // Ищет запись с совпадающим логином и паролем

            if (user != null) // Пользователь найден — авторизация успешна
            {
                CurrentUser = user; // Запоминаем пользователя для проверки ролей на других страницах
                FrameOdb.frameMain.Navigate(new PageMain()); // Переход на главное меню
            }
            else // Логин или пароль неверны
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка", // Текст и заголовок окна сообщения
                    MessageBoxButton.OK, MessageBoxImage.Error); // Одна кнопка OK, иконка ошибки
            }
        }

        private void BtnGuest_Click(object sender, RoutedEventArgs e) // Обработчик «Войти как гость»
        {
            CurrentUser = null; // Явно сбрасываем пользователя — ограниченные права
            FrameOdb.frameMain.Navigate(new PageMain()); // Главное меню без авторизации
        }

        private void TbLogin_TextChanged(object sender, TextChangedEventArgs e) // Событие изменения текста в поле логина (из XAML)
        {
            // Пустой обработчик — зарезервирован для будущей логики (например, валидации)
        }
    }
}
