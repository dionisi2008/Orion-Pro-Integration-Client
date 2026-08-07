# 🚀 Orion Pro Integration Client

**Неофициальный клиент для интеграции с модулем «Орион Про» через JSON‑RPC 2.0.**

[![.NET](https://img.shields.io/badge/.NET-10.0-blue)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/license-MIT-green)](LICENSE)

---

## 📖 О проекте

Этот проект представляет собой **полностью типобезопасный, асинхронный клиент** для взаимодействия с **модулем интеграции «Орион Про»** (АРМ «Орион Про» версии 1.12 и выше). Клиент написан на C# для .NET 10 и предоставляет удобный доступ ко всем методам, описанным в официальной документации (версия 2.0.1).

> ⚠️ **Важно:** Данная библиотека является **неофициальным решением от сообщества**. Она не связана с АО НВП «Болид» и не поддерживается разработчиками «Орион Про». Используйте на свой страх и риск.

> 🤖 **Об авторстве:** Код клиента создан при содействии AI-ассистента **DeepSeek**. Это результат совместной работы разработчика и искусственного интеллекта, выполненный в рамках сообщественного проекта по интеграции с системой «Орион Про». Исходный код доступен для изучения, модификации и использования в ваших проектах.

### Возможности

- ✅ Полный набор методов API (сотрудники, ключи, события, доступ, устройства, биометрия, визиты, автомобили, организации и т.д.)
- ✅ Встроенное кэширование с настраиваемым сроком жизни
- ✅ Автоматическое обновление токена сессии
- ✅ Режим демонстрации (без реального подключения)
- ✅ Повторные попытки при временных сбоях
- ✅ Предзагрузка всех справочных данных в кэш
- ✅ Сохранение/загрузка кэша в файл
- ✅ События прогресса при предзагрузке
- ✅ Асинхронные потоки для постраничной загрузки больших объёмов данных
- ✅ Полная XML-документация для удобства разработки
- ✅ Легко интегрируется в любое .NET-приложение (консоль, ASP.NET Core, WinForms, WPF)

---

## 🛠 Установка

### 📁 Вручную (рекомендуемый способ)

Скопируйте файл `OrionProClient.cs` в ваш проект. Убедитесь, что у вас есть ссылки на:

- `System.Net.Http`
- `System.Text.Json`
- `System.Threading.Tasks`

> Библиотека не публикуется в NuGet, так как это неофициальное решение. Вы можете свободно использовать и модифицировать код.

---

## 🚀 Быстрый старт

```csharp
using Bolid.OrionPro.Integration; // Пространство имён (можно изменить под себя)

// 1. Настройка клиента
var options = new OrionProClientOptions
{
    BaseUrl = "http://127.0.0.1:8090",          // Адрес модуля интеграции
    DefaultLogin = "admin",                     // Логин (удалённое управление)
    DefaultMd5Password = "5f4dcc3b5aa765d61d8327deb882cf99", // MD5 пароля
    AutoRefreshToken = true,                    // Автоматически продлевать токен
    CacheDurationSeconds = 300                  // Время жизни кэша (сек)
};

// 2. Создаём клиент (можно передать свой логгер)
var client = new OrionProClient(options, new ConsoleLogger());

// 3. Получаем информацию о сервисе
var info = await client.GetServiceInfoAsync();
if (info.Success)
{
    Console.WriteLine($"Версия ПО: {info.OperationResult.SoftwareVersion}");
}

// 4. Получаем список сотрудников (без фото, первые 100)
var persons = await client.GetPersonsAsync(withoutPhoto: true, count: 100);
if (persons.Success && persons.OperationResult != null)
{
    foreach (var p in persons.OperationResult)
        Console.WriteLine($"{p.LastName} {p.FirstName} {p.MiddleName}");
}

// 5. Добавляем новый ключ
var key = new TKeyData
{
    CodeType = 4,                               // Proxy-карта
    Code = "690000002C223801",
    PersonId = 10,
    AccessLevelId = 2,
    StartDate = DateTime.Now,
    EndDate = DateTime.Now.AddYears(10)
};
var result = await client.AddKeyAsync(key);
if (result.Success)
    Console.WriteLine($"Ключ добавлен с ID: {result.OperationResult.Id}");
```

---

## ⚙️ Конфигурация

Все настройки задаются через класс `OrionProClientOptions`:

| Свойство | Тип | По умолчанию | Описание |
|----------|-----|--------------|----------|
| `BaseUrl` | `string` | `"http://127.0.0.1:8090"` | Базовый URL модуля интеграции |
| `IsDemoMode` | `bool` | `false` | Включить демо-режим (без реальных запросов) |
| `CacheDurationSeconds` | `int` | `300` | Время жизни кэша в секундах (0 – отключить кэш) |
| `Timeout` | `TimeSpan` | `5 минут` | Таймаут HTTP-запросов |
| `JsonRpcPath` | `string` | `"/jsonrpc/iorionpro"` | Путь к JSON-RPC эндпоинту |
| `DefaultLogin` | `string?` | `null` | Логин для автоматической авторизации (удалённое управление) |
| `DefaultMd5Password` | `string?` | `null` | MD5-хеш пароля |
| `AutoRefreshToken` | `bool` | `true` | Автоматически продлевать токен при истечении |
| `MaxRetryAttempts` | `int` | `3` | Максимальное число повторных попыток при ошибках |
| `RetryDelayMilliseconds` | `int` | `200` | Начальная задержка между попытками (мс) |
| `PreloadCacheOnStart` | `bool` | `false` | Запускать предзагрузку данных при создании клиента |
| `CacheFilePath` | `string` | `"orion_cache.json"` | Путь к файлу для сохранения/загрузки кэша |
| `LoadCacheFromFileOnStart` | `bool` | `false` | Загружать кэш из файла при старте (в демо-режиме) |
| `SaveCacheOnDispose` | `bool` | `false` | Сохранять кэш в файл при вызове `ShutdownAsync` |

---

## 📚 Примеры использования

### 1️⃣ Получение событий по датам

```csharp
var begin = DateTime.UtcNow.AddDays(-1);
var end = DateTime.UtcNow;
var events = await client.GetEventsAsync(begin, end, null, 0, 100);
if (events.Success)
{
    foreach (var e in events.OperationResult)
        Console.WriteLine($"{e.EventDate:yyyy-MM-dd HH:mm:ss} [{e.EventTypeId}] {e.Description}");
}
```

### 2️⃣ Создание уровня доступа с полномочием на дверь

```csharp
var accessLevel = new TAccessLevel
{
    Name = "Доступ в главный офис",
    Description = "Разрешён проход через центральную дверь"
};
var createResult = await client.CreateAccessLevelAsync(accessLevel);
if (createResult.Success)
{
    var newLevel = createResult.OperationResult;
    var item = new TAccessLevelItem
    {
        ItemType = "ACCESSPOINT",
        ItemId = 1,         // ID двери
        Rights = 1,         // Вход
        TimeWindowId = 1    // Постоянное окно времени
    };
    await client.AddAccessLevelItemAsync(newLevel, item);
}
```

### 3️⃣ Добавление сотрудника и ключа

```csharp
var person = new TPersonData
{
    LastName = "Иванов",
    FirstName = "Иван",
    MiddleName = "Иванович",
    CompanyId = 1,
    DepartmentId = 2,
    PositionId = 3,
    TabNum = "12345"
};
var addPerson = await client.AddPersonAsync(person);
if (addPerson.Success)
{
    var key = new TKeyData
    {
        CodeType = 4,
        Code = "5500000FBA963F01",
        PersonId = addPerson.OperationResult.Id,
        AccessLevelId = 2,
        StartDate = DateTime.Now,
        EndDate = DateTime.Now.AddYears(1)
    };
    await client.AddKeyAsync(key);
}
```

### 4️⃣ Подписка на события (вебхук)

```csharp
var subscribeResult = await client.SubscribeEventsAsync(
    callbackUrl: "http://my-server:8096/jsonrpc",
    jsonRpcMethodName: "onEventReceived",
    eventTypes: new[] { new TEventType { Id = 37 } } // Только события пожара
);
if (subscribeResult.Success)
{
    var subscriptionToken = subscribeResult.OperationResult;
    // Сохраните токен для возможной отписки
}
```

### 5️⃣ Управление дверью (открыть доступ)

```csharp
var controlItems = new[]
{
    new TItem { ItemType = "ACCESSPOINT", ItemId = 1, ComputerId = 1 }
};
var result = await client.ControlItemsAsync(
    token: "ваш_токен",
    items: controlItems,
    command: 0,  // Предоставить доступ
    action: 1,   // Вход
    personId: 1,
    passwordId: 1
);
```

---

## 🧪 Демо-режим

Если у вас нет доступа к реальному модулю интеграции, включите демо-режим:

```csharp
var options = new OrionProClientOptions
{
    BaseUrl = "http://127.0.0.1:8090",
    IsDemoMode = true,
    LoadCacheFromFileOnStart = true,   // Загрузить ранее сохранённые данные
    CacheFilePath = "my_cache.json"
};
var client = new OrionProClient(options);
```

В демо-режиме клиент возвращает данные из предзагруженного кэша (если они есть) или пустые заглушки. Это идеально для разработки и тестирования без реальной системы.

---

## 💾 Кэширование и предзагрузка

### Автоматическое кэширование

При вызовах методов, помеченных как кэшируемые (по умолчанию все `Get`-методы), результат сохраняется в памяти на время, указанное в `CacheDurationSeconds`. Повторные вызовы с теми же параметрами возвращают данные из кэша.

### Предзагрузка всех данных

Метод `PreloadAllDataAsync()` загружает все справочные коллекции (сотрудники, уровни доступа, устройства, зоны и т.д.) в специальный словарь `_preloadedData`. Эти данные используются в демо-режиме и могут быть сохранены в файл для последующей загрузки.

```csharp
// Предзагрузка с отображением прогресса
var progress = new Progress<int>(p => Console.WriteLine($"Прогресс: {p}%"));
await client.PreloadAllDataAsync(token: null, progress: progress);

// Сохранение кэша в файл
await client.SaveCacheToFileAsync("my_cache.json");

// Загрузка кэша из файла
await client.LoadCacheFromFileAsync("my_cache.json");
```

### Получение предзагруженных данных

```csharp
var persons = client.GetPreloadedData<TPersonData[]>("persons");
var accessLevels = client.GetPreloadedData<TAccessLevel[]>("accessLevels");
```

---

## 🔄 Обработка ошибок

Все методы возвращают `TOperationResult<T>`, содержащий:

- `Success` — признак успеха.
- `OperationResult` — данные результата (если `Success == true`).
- `ServiceError` — информация об ошибке (если `Success == false`).

```csharp
var result = await client.GetPersonByIdAsync(123);
if (result.Success)
{
    var person = result.OperationResult;
    // работа с данными
}
else
{
    Console.WriteLine($"Ошибка: {result.ServiceError.Description}");
    Console.WriteLine($"Код: {result.ServiceError.ErrorCode}");
}
```

Клиент автоматически повторяет запросы при временных сетевых ошибках (количество попыток и задержки настраиваются).

---

## 📝 Логирование

Реализуйте интерфейс `IOrionProLogger` и передайте его в конструктор клиента:

```csharp
public class ConsoleLogger : IOrionProLogger
{
    public void LogInformation(string msg) => Console.WriteLine($"[INFO] {msg}");
    public void LogWarning(string msg)   => Console.WriteLine($"[WARN] {msg}");
    public void LogError(string msg)     => Console.WriteLine($"[ERROR] {msg}");
    public void LogError(Exception ex, string msg) => Console.WriteLine($"[ERROR] {msg}: {ex.Message}");
    public void LogDebug(string msg)     => Console.WriteLine($"[DEBUG] {msg}");
}

var client = new OrionProClient(options, new ConsoleLogger());
```

---

## 🧩 Доступные интерфейсы

Клиент реализует все функциональные группы API в виде отдельных интерфейсов:

| Интерфейс | Назначение |
|-----------|------------|
| `ISystemService` | Системные методы (информация о сервисе, типы элементов, группы событий) |
| `IEventService` | Работа с событиями (получение, фильтрация, подписка) |
| `IPersonService` | Сотрудники, ключи, пользовательские поля, причины отсутствия |
| `IAccessControlService` | Уровни доступа, зоны, точки, окна времени, ключи |
| `IDeviceService` | Устройства, зоны, группы зон, считыватели, состояния |
| `IVisitService` | Визиты посетителей |
| `IVehicleService` | Автомобили и связи с сотрудниками |
| `IBiometricService` | Биометрические операции (чтение, конвертация) |
| `IOrganizationService` | Организации, подразделения, должности, группы эвакуации, комнаты |
| `IChangeLogService` | Журнал изменений БД |
| `IAuthService` | Авторизация (токены) |
| `IControlService` | Управление элементами, АЦП, сценарии |

Все методы асинхронны и поддерживают `CancellationToken`.

---

## 🤝 Вклад в проект

Вы можете свободно форкать, модифицировать и использовать код в своих проектах. Если вы нашли ошибку или хотите улучшить библиотеку, создайте Issue или Pull Request. Сообщество открыто для улучшений!

---

## 📄 Лицензия

MIT License. Используйте свободно в коммерческих и некоммерческих проектах. Автор не несёт ответственности за возможные проблемы при использовании данной библиотеки с реальным оборудованием.

---

## ⚠️ Предупреждение

Данная библиотека является **неофициальной** и создана энтузиастами. Она не имеет отношения к АО НВП «Болид». Используйте её с осторожностью, особенно в production-средах. Перед внедрением рекомендуется тщательное тестирование.

---

## 🌟 Благодарности

- Спасибо всем разработчикам, которые внесли свой вклад в изучение и документирование протокола взаимодействия с модулем интеграции «Орион Про».
- Особая благодарность AI-ассистенту **DeepSeek** за помощь в генерации исходного кода клиента.

---

Удачи в интеграции! 🚀
```
