using Shoes_shop.Database; // Orders, PickupPoints, Users, OrderStatuses
using System; // DateTime, Exception
using System.Collections.Generic; // Шаблон
using System.Linq; // Where, ToList
using System.Windows; // Page, MessageBox
using System.Windows.Controls; // ComboBox, DatePicker

namespace Shoes_shop.Pages
{
    public partial class PageEditOrder : Page // Форма создания/редактирования заказа
    {
        private Orders _currentOrder; // Редактируемый заказ; при создании заполняется в BtnSave

        public PageEditOrder(Orders order = null) // order == null — новый заказ
        {
            InitializeComponent(); // Поля дат, ComboBox, кнопки из XAML
            LoadComboBoxes(); // Заполнение выпадающих списков из БД

            if (order != null) // Режим редактирования
            {
                _currentOrder = order; // Сохраняем ссылку на сущность из списка
                LoadOrderData(); // Подставляем значения в поля формы
            }
        }

        private void LoadComboBoxes() // Справочники для формы
        {
            // Пункты выдачи
            CbPickupPoint.ItemsSource = ConnectOdb.conObj.PickupPoints.ToList(); // Все пункты самовывоза

            // Клиенты: фильтрация по RoleId с защитой от null
            var clients = ConnectOdb.conObj.Users
                .Where(u => u.RoleId == 1) // RoleId = 1 — роль «Клиент» в вашей БД
                .ToList();

            CbCustomer.ItemsSource = clients; // Список клиентов в ComboBox

            CbCustomer.SelectedValuePath = "Id"; // При сохранении берём Id выбранного пользователя

            // Статусы заказа
            CbStatus.ItemsSource = ConnectOdb.conObj.OrderStatuses.ToList();
            CbStatus.DisplayMemberPath = "StatusName"; // В списке показываем название статуса
        }

        private void LoadOrderData() // Заполнение полей при редактировании
        {
            TbOrderNumber.Text = _currentOrder.OrderNumber.ToString(); // Номер только для просмотра
            DpOrderDate.SelectedDate = _currentOrder.OrderDate; // Дата оформления
            DpDeliveryDate.SelectedDate = _currentOrder.DeliveryDate; // Дата доставки

            CbPickupPoint.SelectedValue = _currentOrder.PickupPointId; // Выбор пункта выдачи по Id
            CbCustomer.SelectedValue = _currentOrder.CustomerId; // Клиент
            CbStatus.SelectedValue = _currentOrder.StatusId; // Статус

            TbPickupCode.Text = _currentOrder.PickupCode; // Код получения заказа
        }


        private void BtnSave_Click(object sender, RoutedEventArgs e) // Сохранение в БД
        {
            try
            {
                if (_currentOrder == null) // Новый заказ
                {
                    _currentOrder = new Orders(); // Пустая сущность
                    ConnectOdb.conObj.Orders.Add(_currentOrder); // INSERT при SaveChanges
                }

                _currentOrder.OrderDate = DpOrderDate.SelectedDate ?? DateTime.Today; // Если дата не выбрана — сегодня
                _currentOrder.DeliveryDate = DpDeliveryDate.SelectedDate; // Может быть null
                _currentOrder.PickupPointId = ((PickupPoints)CbPickupPoint.SelectedItem)?.Id ?? 0; // Id пункта или 0
                _currentOrder.CustomerId = ((Users)CbCustomer.SelectedItem)?.Id ?? 0; // Id клиента
                _currentOrder.StatusId = ((OrderStatuses)CbStatus.SelectedItem)?.Id ?? 0; // Id статуса
                _currentOrder.PickupCode = TbPickupCode.Text; // Текст кода из TextBox

                ConnectOdb.conObj.SaveChanges(); // UPDATE или INSERT в SQL Server

                MessageBox.Show("Заказ сохранён", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                FrameOdb.frameMain.GoBack(); // Возврат на PageOrders (предыдущая страница в журнале Frame)
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private void BtnCancel_Click(object sender, RoutedEventArgs e) // Отмена без сохранения
        {
            FrameOdb.frameMain.GoBack(); // Назад к списку заказов
        }
    }
}
