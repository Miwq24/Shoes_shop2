using System; // Базовые типы .NET
using System.Collections.Generic; // Коллекции — шаблонный using
using System.Linq; // LINQ — не используется
using System.Text; // Строки — не используется
using System.Threading.Tasks; // Задачи — не используется
using System.Windows.Controls; // Элемент Frame для навигации между страницами

namespace Shoes_shop.Database // Слой «инфраструктуры» навигации
{
    internal class FrameOdb // Хранит ссылку на Frame главного окна для перехода между Page
    {
        public static Frame frameMain; // Статическая ссылка на FrmMain из MainWindow — доступна из любой страницы
    }
}
