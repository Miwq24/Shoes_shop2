using Shoes_shop.Database; // Orders, OrderItems, ConnectOdb
using System; // Exception, int.TryParse
using System.Collections.Generic; // List
using System.Linq; // Include, Any, FirstOrDefault
using System.Windows; // Page, MessageBox
using System.Windows.Controls; // ListView, Button, SelectionChanged

namespace Shoes_shop.Pages
{
    public partial class PageOrders : Page // Страница списка заказов
    {
        private List<Orders> _allOrders; // Кэш заказов для быстрого обновления списка после удаления

        public PageOrders() // Конструктор
        {
            InitializeComponent(); // ListView заказов и кнопки из XAML
            Loaded += PageOrders_Loaded; // Подписка: при каждом показе страницы обновляем данные
            LoadOrders(); // Первая загрузка
            CheckRole(); // Кнопки добавления/удаления только для админа
        }

        private void PageOrders_Loaded(object sender, RoutedEventArgs e) // Событие Loaded — страница отображена
        {
            LoadOrders(); // Перезагрузка после возврата с формы редактирования (актуальные статусы)
        }

        private void LoadOrders() // SELECT заказов со связанными таблицами
        {
            _allOrders = ConnectOdb.conObj.Orders
                .Include("PickupPoints") // Пункт выдачи для отображения в списке
                .Include("Users") // Клиент
                .Include("OrderStatuses") // Статус заказа
                .ToList();

            LvOrders.ItemsSource = _allOrders; // Привязка к ListView
        }

        private void RefreshOrders() // Принудительное обновление отображения ListView
        {
            LvOrders.ItemsSource = null; // Сброс привязки
            LvOrders.ItemsSource = _allOrders; // Повторная привязка — WPF перерисует список
        }

        private void CheckRole() // Настройка UI по роли
        {
            var user = LoginWindow.CurrentUser;
            if (user != null && user.UserRoles.RoleName.ToLower() == "администратор")
            {
                BtnAddOrder.Visibility = Visibility.Visible; // Создание заказа
                ColDeleteOrder.Width = 80; // Колонка удаления
            }
            else
            {
                BtnAddOrder.Visibility = Visibility.Collapsed; // Менеджер видит список, но не добавляет через эту кнопку
                ColDeleteOrder.Width = 0; // Скрываем колонку удаления
            }
        }

        private void LvOrders_SelectionChanged(object sender, SelectionChangedEventArgs e) // Выбор строки заказа
        {
            if (e.OriginalSource is Button) return; // Клик по кнопке «Удалить» не должен открывать редактирование
            if (LvOrders.SelectedItem == null) return;

            var user = LoginWindow.CurrentUser;
            if (user?.UserRoles.RoleName.ToLower() != "администратор") return; // Редактирование только админ

            var order = (Orders)LvOrders.SelectedItem;
            FrameOdb.frameMain.Navigate(new PageEditOrder(order)); // Форма редактирования существующего заказа
            LvOrders.SelectedItem = null; // Сброс выделения
        }

        private void BtnAddOrder_Click(object sender, RoutedEventArgs e) => // Создать новый заказ
            FrameOdb.frameMain.Navigate(new PageEditOrder(null)); // null — новый объект Orders при сохранении

        private void BtnDeleteOrder_Click(object sender, RoutedEventArgs e) // Удаление заказа из строки
        {
            var role = LoginWindow.CurrentUser?.UserRoles.RoleName?.ToLower();
            if (role != "администратор") return;

            var btn = sender as Button;
            var orderNumberObj = btn?.Tag; // Номер заказа из Tag кнопки
            if (btn == null || orderNumberObj == null) return;

            int orderNumber;
            if (!int.TryParse(orderNumberObj.ToString(), out orderNumber)) return; // Некорректный номер

            var hasItems = ConnectOdb.conObj.OrderItems
                .Any(oi => oi.OrderNumber == orderNumber); // Есть позиции в заказе

            if (hasItems)
            {
                MessageBox.Show("Нельзя удалить заказ с товарами. Сначала удалите элементы заказа.",
                    "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show("Удалить заказ?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                var order = ConnectOdb.conObj.Orders
                    .FirstOrDefault(o => o.OrderNumber == orderNumber);

                if (order != null)
                {
                    ConnectOdb.conObj.Orders.Remove(order);
                    ConnectOdb.conObj.SaveChanges();

                    _allOrders.Remove(order); // Синхронизация кэша
                    RefreshOrders();

                    MessageBox.Show("Заказ удалён", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e) => // Возврат в главное меню
            FrameOdb.frameMain.Navigate(new PageMain());
    }
}
