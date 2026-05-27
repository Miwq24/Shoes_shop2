using Shoes_shop.Database; // Сущности Products, Suppliers и контекст БД
using System; // Exception, TimeSpan
using System.Collections.Generic; // List<T>
using System.Linq; // Where, OrderBy, Include
using System.Windows; // Page, MessageBox, Visibility
using System.Windows.Controls; // ListView, Button, ComboBox
using System.Windows.Media; // Brushes, BrushConverter
using System.Windows.Threading; // DispatcherTimer — таймер в UI-потоке
using System.Windows.Navigation; // Navigate

namespace Shoes_shop.Pages
{
    /// <summary>
    /// Логика взаимодействия для PageProduct.xaml — каталог товаров с поиском, фильтрами и CRUD для администратора.
    /// </summary>
    public partial class PageProduct : Page // Страница каталога обуви
    {
        private List<Products> _allProducts; // Полный список товаров из БД (кэш для фильтрации без повторных запросов)
        private List<Suppliers> _suppliers; // Список поставщиков для ComboBox
        private DispatcherTimer _styleTimer; // Таймер для периодического применения цветов строк ListView

        public PageProduct() // Конструктор страницы
        {
            InitializeComponent(); // ListView, поиск, фильтры из XAML
            LoadData(); // Загрузка товаров и поставщиков из БД
            CheckRole(); // Показ кнопок добавления/удаления по роли пользователя

            // Настройка и запуск таймера
            _styleTimer = new DispatcherTimer // Создаём таймер, работающий в потоке интерфейса
            {
                Interval = TimeSpan.FromMilliseconds(200) // Срабатывает каждые 200 мс
            };
            _styleTimer.Tick += (s, e) => ApplyVisualStyles(); // На каждый тик перекрашиваем строки списка
            _styleTimer.Start(); // Запускаем таймер (нужно, т.к. контейнеры ListView создаются с задержкой)
        }

        private void LoadData() // Первичная загрузка данных
        {
            _allProducts = ConnectOdb.conObj.Products // Запрос к таблице Products
                .Include("ProductNamesDict") // Подгружаем наименование по связи
                .Include("ProductCategories") // Категорию
                .Include("Manufacturers") // Производителя
                .Include("Suppliers") // Поставщика
                .ToList(); // Выполняем запрос и материализуем в список

            _suppliers = ConnectOdb.conObj.Suppliers.ToList(); // Все поставщики для фильтра

            // Добавляем виртуального поставщика "Все поставщики" с Id = 0
            _suppliers.Insert(0, new Suppliers { Id = 0, SupplierName = "Все поставщики" }); // Первый пункт — без фильтра по поставщику

            CbSupplier.ItemsSource = _suppliers; // Привязка списка к ComboBox
            CbSupplier.DisplayMemberPath = "SupplierName"; // В выпадающем списке показываем имя
            CbSupplier.SelectedValuePath = "Id"; // При выборе значение — Id поставщика
            CbSupplier.SelectedIndex = 0; // По умолчанию «Все поставщики»

            UpdateProductList(); // Отображаем товары в ListView
        }

        private void UpdateProductList() // Фильтрация, сортировка и обновление ListView
        {
            if (_allProducts == null) return; // Защита, если данные ещё не загружены

            var filtered = _allProducts.AsEnumerable(); // Начинаем с полного списка (IEnumerable для цепочки Where)

            // Поиск
            if (!string.IsNullOrWhiteSpace(TbSearch.Text)) // Если в поле поиска есть текст
            {
                var search = TbSearch.Text.ToLower(); // Строка поиска без учёта регистра
                filtered = filtered.Where(p => // Оставляем товары, где совпадение в любом из полей
                    p.Article.ToLower().Contains(search) || // Артикул
                    (p.ProductNamesDict != null && p.ProductNamesDict.NameValue.ToLower().Contains(search)) || // Наименование
                    (p.Description != null && p.Description.ToLower().Contains(search))); // Описание
            }

            // Фильтр по поставщику
            if (CbSupplier.SelectedValue is int supplierId && supplierId > 0) // Выбран конкретный поставщик (не 0)
            {
                filtered = filtered.Where(p => p.SupplierId == supplierId); // Только его товары
            }

            // Сортировка
            if (CbSort.SelectedItem != null) // ComboBox сортировки заполнен
            {
                if (CbSort.SelectedIndex == 0) // Первый пункт — по возрастанию остатка
                    filtered = filtered.OrderBy(p => p.StockQuantity);
                else // Второй пункт — по убыванию
                    filtered = filtered.OrderByDescending(p => p.StockQuantity);
            }

            LvProducts.ItemsSource = filtered.ToList(); // Привязываем итоговый список к ListView
            ApplyVisualStyles(); // Сразу пробуем применить цвета строк
        }

        private void ApplyVisualStyles() // Подсветка строк: нет на складе / большая скидка
        {
            LvProducts.UpdateLayout(); // Принудительно создаёт визуальные контейнеры элементов списка

            foreach (var item in LvProducts.Items) // Перебор каждого товара в списке
            {
                var listViewItem = (ListViewItem)LvProducts.ItemContainerGenerator.ContainerFromItem(item); // UI-контейнер строки
                if (listViewItem == null) continue; // Контейнер ещё не создан — пропускаем

                var product = (Products)item; // Сущность товара из элемента списка

                if (product.StockQuantity == 0) // Нет на складе
                {
                    listViewItem.Background = Brushes.LightBlue; // Голубой фон по ТЗ
                }
                else if (product.DiscountPercent > 15) // Скидка больше 15%
                {
                    listViewItem.Background = (Brush)new BrushConverter().ConvertFromString("#2E8B57"); // Зелёный фон (SeaGreen)
                    listViewItem.Foreground = Brushes.White; // Белый текст для контраста
                }
            }
        }

        private void CheckRole() // Видимость панели управления по роли
        {
            var user = LoginWindow.CurrentUser; // Текущий пользователь

            if (user == null) return; // Гость — только просмотр, выходим

            var role = user.UserRoles.RoleName.ToLower(); // Роль в нижнем регистре

            if (role == "менеджер" || role == "администратор") // Может искать, фильтровать, сортировать
            {
                SpControls.Visibility = Visibility.Visible; // Панель поиска и фильтров
            }

            if (role == "администратор") // Только админ добавляет и удаляет
            {
                BtnAddProduct.Visibility = Visibility.Visible; // Кнопка «Добавить товар»
                ColDelete.Width = 80; // Колонка с кнопкой удаления в GridView
            }
        }

        private void TbSearch_TextChanged(object sender, TextChangedEventArgs e) // Изменение текста поиска
        {
            UpdateProductList(); // Пересчитываем список при каждом символе
        }

        private void CbSupplier_SelectionChanged(object sender, SelectionChangedEventArgs e) // Смена поставщика в ComboBox
        {
            UpdateProductList(); // Перефильтровать список по SupplierId
        }

        private void CbSort_SelectionChanged(object sender, SelectionChangedEventArgs e) // Смена порядка сортировки
        {
            UpdateProductList(); // OrderBy / OrderByDescending по StockQuantity
        }

        private void LvProducts_SelectionChanged(object sender, SelectionChangedEventArgs e) // Клик по строке товара
        {
            if (LvProducts.SelectedItem == null) return; // Ничего не выбрано

            var user = LoginWindow.CurrentUser;
            if (user?.UserRoles.RoleName.ToLower() != "администратор") return; // Редактирование только у админа

            var product = (Products)LvProducts.SelectedItem; // Выбранный товар
            FrameOdb.frameMain.Navigate(new PageEditNew(product)); // Форма редактирования с передачей товара
            LvProducts.SelectedItem = null; // Сбрасываем выделение, чтобы повторный клик снова срабатывал
        }

        private void BtnAddProduct_Click(object sender, RoutedEventArgs e) // «Добавить товар»
        {
            FrameOdb.frameMain.Navigate(new PageEditNew(null)); // null — режим создания нового товара
        }

        private void BtnDeleteProduct_Click(object sender, RoutedEventArgs e) // Кнопка «Удалить» в строке списка
        {
            // Проверяем права администратора
            var role = LoginWindow.CurrentUser?.UserRoles.RoleName?.ToLower();
            if (role != "администратор") return; // Не админ — выходим без действий

            var btn = sender as Button; // Кнопка, на которую нажали
            var article = btn?.Tag as string; // В Tag из XAML передан артикул товара

            if (btn == null || string.IsNullOrEmpty(article)) return; // Нет данных для удаления

            // Проверяем, есть ли товар в заказах
            var hasOrders = ConnectOdb.conObj.OrderItems
                .Any(oi => oi.ProductArticle == article); // true, если товар хоть раз заказывали

            if (hasOrders)
            {
                MessageBox.Show("Нельзя удалить товар, который присутствует в заказах",
                    "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Подтверждение удаления
            var result = MessageBox.Show("Удалить товар?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes) return; // Пользователь отменил

            try
            {
                // Удаляем товар из БД
                var product = ConnectOdb.conObj.Products
                    .FirstOrDefault(p => p.Article == article); // Находим сущность по артикулу

                if (product != null)
                {
                    ConnectOdb.conObj.Products.Remove(product); // Помечаем на удаление в контексте EF
                    ConnectOdb.conObj.SaveChanges(); // SQL DELETE в базе

                    // Обновляем локальную коллекцию и список
                    _allProducts.Remove(product); // Убираем из кэша без повторного SELECT
                    UpdateProductList(); // Обновляем ListView

                    MessageBox.Show("Товар удалён", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex) // Ошибка БД или сети
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e) // «Назад» в главное меню
        {
            _styleTimer?.Stop(); // Останавливаем таймер, чтобы не тикал на другой странице
            FrameOdb.frameMain.Navigate(new PageMain());
        }
    }
}
