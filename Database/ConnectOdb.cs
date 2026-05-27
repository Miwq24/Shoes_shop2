using System; // Базовые типы .NET
using System.Collections.Generic; // Коллекции — не используются здесь, остались от шаблона
using System.Linq; // LINQ — не используется в этом файле
using System.Text; // Работа со строками — не используется
using System.Threading.Tasks; // Асинхронность — не используется

namespace Shoes_shop.Database // Пространство имён для слоя доступа к данным
{
    internal class ConnectOdb // Внутренний класс: единая точка хранения контекста Entity Framework
    {
        public static ShopDatabaseEntities conObj; // Статическое поле — один общий контекст БД на всё приложение
    }
}
