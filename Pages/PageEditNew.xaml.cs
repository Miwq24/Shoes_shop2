using Microsoft.Win32; // OpenFileDialog — выбор файла изображения
using Shoes_shop.Database; // Products и справочники
using System; // DateTime, Exception, AppDomain
using System.IO; // File, Path, Directory
using System.Linq; // ToList, Find
using System.Windows; // Page, MessageBox
using System.Windows.Controls; // ComboBox, TextBox
using System.Windows.Input; // PreviewTextInput — фильтр ввода
using System.Windows.Media.Imaging; // BitmapImage для превью фото

namespace Shoes_shop.Pages
{
    public partial class PageEditNew : Page // Форма добавления/редактирования товара
    {
        private Products _product; // Сущность товара, которую сохраняем в БД
        private string _photoPath; // Путь к файлу фото на диске (поле PhotoPath в БД)

        public PageEditNew(Products product = null) // product == null — новый товар
        {
            InitializeComponent(); // Поля артикула, цены, ComboBox из XAML
            LoadComboBoxes(); // Справочники: название, категория, производитель, поставщик

            if (product != null) // Редактирование существующего
            {
                _product = product;
                LoadProductData(); // Заполнение формы
                TbArticle.IsReadOnly = true; // Артикул — первичный ключ, менять нельзя
            }
            else // Создание нового
            {
                _product = new Products(); // Пустой объект для Add
                TbArticle.IsReadOnly = false; // Артикул вводит пользователь
                TbArticle.Focus(); // Курсор в поле артикула
            }
        }

        private void LoadComboBoxes() // Загрузка справочников из БД
        {
            CbName.ItemsSource = ConnectOdb.conObj.ProductNamesDict.ToList();
            CbCategory.ItemsSource = ConnectOdb.conObj.ProductCategories.ToList();
            CbManufacturer.ItemsSource = ConnectOdb.conObj.Manufacturers.ToList();
            CbSupplier.ItemsSource = ConnectOdb.conObj.Suppliers.ToList();
        }

        private void LoadProductData() // Поля формы из объекта _product
        {
            TbArticle.Text = _product.Article;
            CbName.SelectedValue = _product.NameId;
            CbCategory.SelectedValue = _product.CategoryId;
            CbManufacturer.SelectedValue = _product.ManufacturerId;
            CbSupplier.SelectedValue = _product.SupplierId;
            TbPrice.Text = _product.Price.ToString("F2"); // Цена с двумя знаками после запятой
            TbUnit.Text = _product.Unit; // Единица измерения (шт., пара)
            TbQuantity.Text = _product.StockQuantity.ToString();
            TbDiscount.Text = _product.DiscountPercent.ToString();
            TbDescription.Text = _product.Description;
            _photoPath = _product.PhotoPath; // Запоминаем путь для сохранения

            LoadImage(_photoPath); // Показ превью, если файл есть
        }

        private void LoadImage(string path) // Отображение картинки в ImgProduct
        {
            if (!string.IsNullOrEmpty(path) && File.Exists(path)) // Путь задан и файл существует
            {
                try
                {
                    var bitmap = new BitmapImage(); // WPF-изображение
                    bitmap.BeginInit(); // Начало настройки до загрузки
                    bitmap.UriSource = new Uri(path); // Источник — локальный файл
                    bitmap.DecodePixelWidth = 300; // Уменьшение для быстрой загрузки превью
                    bitmap.CacheOption = BitmapCacheOption.OnLoad; // Загрузить сразу, можно закрыть файл
                    bitmap.EndInit(); // Завершение и загрузка
                    ImgProduct.Source = bitmap; // Привязка к Image на форме
                }
                catch { } // Битый файл — молча не показываем
            }
        }

        private void BtnLoadPhoto_Click(object sender, RoutedEventArgs e) // Кнопка «Загрузить фото»
        {
            var dialog = new OpenFileDialog // Стандартный диалог Windows
            {
                Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp", // Только картинки
                Title = "Выберите фото товара"
            };

            if (dialog.ShowDialog() != true) return; // Пользователь отменил

            var imagesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images"); // Папка Images рядом с .exe
            Directory.CreateDirectory(imagesDir); // Создать, если нет

            var fileName = Path.GetFileName(dialog.FileName); // Имя без пути
            _photoPath = Path.Combine(imagesDir, fileName); // Целевой путь копии

            if (File.Exists(_photoPath)) // Файл с таким именем уже есть
            {
                var name = Path.GetFileNameWithoutExtension(fileName);
                var ext = Path.GetExtension(fileName);
                _photoPath = Path.Combine(imagesDir, $"{name}_{DateTime.Now:yyyyMMdd_HHmmss}{ext}"); // Уникальное имя с датой/временем
            }

            File.Copy(dialog.FileName, _photoPath, true); // Копируем выбранный файл в Images
            LoadImage(_photoPath); // Обновляем превью
        }

        private bool TryGetDecimal(string text, out decimal result) // Проверка неотрицательного decimal (цена)
        {
            result = 0;
            return decimal.TryParse(text, out result) && result >= 0;
        }

        private bool TryGetInt(string text, out int result, int min = 0, int max = int.MaxValue) // Проверка int в диапазоне
        {
            result = 0;
            return int.TryParse(text, out result) && result >= min && result <= max;
        }

        private int GetId(ComboBox cb) => cb.SelectedValue is int id ? id : 0; // Id из ComboBox или 0, если не выбрано

        private bool Validate() // Проверка полей перед сохранением
        {
            var article = TbArticle.Text?.Trim();
            if (string.IsNullOrEmpty(article))
                return ShowError("Введите артикул");

            var existing = ConnectOdb.conObj.Products.Find(article); // Поиск по ключу в контексте
            if (existing != null && _product.Article != article) // Другой товар уже с таким артикулом
                return ShowError($"Артикул «{article}» уже занят");

            if (GetId(CbName) == 0)
                return ShowError("Выберите наименование");

            if (!TryGetDecimal(TbPrice.Text, out _))
                return ShowError("Некорректная цена");

            if (!TryGetInt(TbQuantity.Text, out _))
                return ShowError("Некорректное количество");

            if (!TryGetInt(TbDiscount.Text, out var disc, 0, 100))
                return ShowError("Скидка должна быть от 0 до 100");

            return true; // Всё ок
        }

        private bool ShowError(string message) // MessageBox + false для прерывания сохранения
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!Validate()) return; // Не сохраняем при ошибках валидации

            try
            {
                _product.Article = TbArticle.Text.Trim();
                _product.NameId = GetId(CbName);
                _product.CategoryId = GetId(CbCategory);
                _product.ManufacturerId = GetId(CbManufacturer);
                _product.SupplierId = GetId(CbSupplier);
                _product.Price = decimal.Parse(TbPrice.Text);
                _product.Unit = TbUnit.Text?.Trim() ?? "шт."; // По умолчанию «шт.»
                _product.StockQuantity = int.Parse(TbQuantity.Text);
                _product.DiscountPercent = int.Parse(TbDiscount.Text);
                _product.Description = TbDescription.Text?.Trim();
                _product.PhotoPath = _photoPath; // Путь к скопированному файлу

                if (ConnectOdb.conObj.Products.Find(_product.Article) == null) // Новый товар в контексте
                    ConnectOdb.conObj.Products.Add(_product); // INSERT

                ConnectOdb.conObj.SaveChanges(); // Запись в БД

                MessageBox.Show("Товар сохранён ✓", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                FrameOdb.frameMain.Navigate(new PageProduct()); // Возврат в каталог
            }
            catch (Exception ex)
            {
                ShowError($"Не удалось сохранить: {ex.Message}");
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e) => FrameOdb.frameMain.Navigate(new PageProduct()); // Без сохранения

        private void NumberInput_PreviewTextInput(object sender, TextCompositionEventArgs e) // Разрешить только цифры и разделитель
        {
            e.Handled = !char.IsDigit(e.Text, 0) && e.Text != "," && e.Text != "."; // Handled=true — символ не вводится
        }

        private void TbPrice_Pasting(object sender, DataObjectPastingEventArgs e) // Вставка в поле цены
        {
            if (e.DataObject.GetDataPresent(typeof(string))) // В буфере текст
            {
                var text = (e.DataObject.GetData(typeof(string)) as string)?.Replace('.', ','); // Точка → запятая для ru-RU
                if (!string.IsNullOrEmpty(text))
                    e.DataObject.SetData(text); // Подменяем вставляемый текст
            }
        }
    }
}
