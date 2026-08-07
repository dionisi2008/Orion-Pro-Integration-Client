// ========================================================================
//  Orion Pro Integration Client for .NET 10 (net10.0)
//  Полная XML-документация для всех публичных членов.
// ========================================================================

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Bolid.OrionPro.Integration
{
    // =====================================================================
    //  1. МОДЕЛИ ДАННЫХ (все структуры, описанные в документации)
    // =====================================================================

    /// <summary>Информация об ошибке, возвращаемая сервисом интеграции.</summary>
    public class TServiceError
    {
        /// <summary>Код ошибки.</summary>
        public string ErrorCode { get; set; } = string.Empty;
        /// <summary>Текстовое описание ошибки.</summary>
        public string Description { get; set; } = string.Empty;
        /// <summary>Сообщение внутреннего исключения (если есть).</summary>
        public string InnerExceptionMessage { get; set; } = string.Empty;
    }

    /// <summary>Результат операции с типизированным результатом.</summary>
    /// <typeparam name="T">Тип данных, возвращаемых в случае успеха.</typeparam>
    public class TOperationResult<T>
    {
        /// <summary>Признак успешности операции.</summary>
        public bool Success { get; set; }
        /// <summary>Результат операции (заполнен, если Success = true).</summary>
        public T? OperationResult { get; set; }
        /// <summary>Информация об ошибке (заполнена, если Success = false).</summary>
        public TServiceError? ServiceError { get; set; }
    }

    /// <summary>Информация о модуле интеграции и подключённом ПО "Орион Про".</summary>
    public class TServiceInfo
    {
        /// <summary>Версия модуля интеграции.</summary>
        public string ServiceVersion { get; set; } = string.Empty;
        /// <summary>Версия ПО АРМ «Орион Про».</summary>
        public string SoftwareVersion { get; set; } = string.Empty;
        /// <summary>Наименование АРМ «Орион Про».</summary>
        public string SoftwareName { get; set; } = string.Empty;
        /// <summary>Версия базы данных АРМ «Орион Про».</summary>
        public string DatabaseVersion { get; set; } = string.Empty;
        /// <summary>Текущее время на сервере.</summary>
        public DateTime ServerTime { get; set; }
    }

    /// <summary>Информация о типе элемента системы (вход, устройство, считыватель и т.д.).</summary>
    public class TItemTypeInfo
    {
        /// <summary>Тип элемента (например, "LOOP", "DEVICE").</summary>
        public string ItemType { get; set; } = string.Empty;
        /// <summary>Подтип элемента.</summary>
        public int AdditionalType { get; set; }
        /// <summary>Название типа.</summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>Версия устройства (для приборов).</summary>
        public int DeviceVersion { get; set; }
        /// <summary>Идентификатор группы событий для данного типа элемента.</summary>
        public int EventGroupId { get; set; }
    }

    /// <summary>Тип события в системе.</summary>
    public class TEventType
    {
        /// <summary>Уникальный идентификатор типа события.</summary>
        public int Id { get; set; }
        /// <summary>Международное обозначение (код события).</summary>
        public string CharId { get; set; } = string.Empty;
        /// <summary>Описание события.</summary>
        public string Description { get; set; } = string.Empty;
        /// <summary>Комментарий к событию.</summary>
        public string Comments { get; set; } = string.Empty;
        /// <summary>Название категории события.</summary>
        public string Category { get; set; } = string.Empty;
        /// <summary>Цвет события в формате RGB (hex).</summary>
        public string HexColor { get; set; } = string.Empty;
        /// <summary>Признак тревожного события.</summary>
        public bool IsAlarm { get; set; }
    }

    /// <summary>Флаги доступа, возвращаемые в событии прохода.</summary>
    public class TAccessFlags
    {
        /// <summary>Идентификатор заблокирован.</summary>
        public bool IsBlocked { get; set; }
        /// <summary>Нет прав доступа.</summary>
        public bool IsNoRights { get; set; }
        /// <summary>Нарушено правило anti-passback.</summary>
        public bool IsBrokenAntipassback { get; set; }
        /// <summary>Нарушение окна времени.</summary>
        public bool IsBrokenTimeWindow { get; set; }
        /// <summary>Истёк или не начался срок действия идентификатора.</summary>
        public bool IsExpired { get; set; }
        /// <summary>Ошибка ввода дополнительного кода.</summary>
        public bool IsAdditionalCodeInputError { get; set; }
        /// <summary>Предъявлен код принуждения.</summary>
        public bool IsDuressCode { get; set; }
        /// <summary>Ошибка подтверждающего кода.</summary>
        public bool IsConfirmationCodeError { get; set; }
        /// <summary>Ожидание подтверждения по кнопке.</summary>
        public bool IsConfirmationWaiting { get; set; }
    }

    /// <summary>Событие, зарегистрированное в системе.</summary>
    public class TEvent
    {
        /// <summary>Уникальный идентификатор записи в журнале событий.</summary>
        public int Id { get; set; }
        /// <summary>GUID события.</summary>
        public string EventId { get; set; } = string.Empty;
        /// <summary>Идентификатор типа события (ссылка на <see cref="TEventType.Id"/>).</summary>
        public int EventTypeId { get; set; }
        /// <summary>Дата и время события.</summary>
        public DateTime EventDate { get; set; }
        /// <summary>Описание события (комментарий).</summary>
        public string Description { get; set; } = string.Empty;
        /// <summary>Идентификатор компьютера, с которого зарегистрировано событие.</summary>
        public int ComputerId { get; set; }
        /// <summary>Номер последовательного порта.</summary>
        public int ComPortNumber { get; set; }
        /// <summary>Адрес сетевого контроллера (PKU).</summary>
        public int PKUAddress { get; set; }
        /// <summary>Адрес устройства.</summary>
        public int DevAddress { get; set; }
        /// <summary>Адрес зоны (для зон и шлейфов).</summary>
        public int ZoneAddress { get; set; }
        /// <summary>Идентификатор точки доступа (двери).</summary>
        public int AccessPointId { get; set; }
        /// <summary>Наименование точки доступа.</summary>
        public string AccessPointName { get; set; } = string.Empty;
        /// <summary>Идентификатор зоны доступа.</summary>
        public int AccessZoneId { get; set; }
        /// <summary>Режим прохода: 0 – не определён, 1 – вход, 2 – выход.</summary>
        public int PassMode { get; set; }
        /// <summary>Номер карты доступа.</summary>
        public string CardNo { get; set; } = string.Empty;
        /// <summary>Идентификатор сотрудника (владельца ключа).</summary>
        public int PersonId { get; set; }
        /// <summary>Фамилия владельца ключа.</summary>
        public string LastName { get; set; } = string.Empty;
        /// <summary>Имя владельца ключа.</summary>
        public string FirstName { get; set; } = string.Empty;
        /// <summary>Отчество владельца ключа.</summary>
        public string MiddleName { get; set; } = string.Empty;
        /// <summary>Дата рождения владельца ключа.</summary>
        public DateTime? BirthDate { get; set; }
        /// <summary>Табельный номер владельца ключа.</summary>
        public string TabNum { get; set; } = string.Empty;
        /// <summary>Идентификатор элемента, по которому произошло событие.</summary>
        public int ItemId { get; set; }
        /// <summary>Тип элемента (SECTION, LOOP, DEVICE, READER, RELAY, ACCESSZONE, ACCESSPOINT, SECTIONGROUP).</summary>
        public string ItemType { get; set; } = string.Empty;
        /// <summary>Идентификатор зоны/группы зон в зависимости от ItemType.</summary>
        public int SectionId { get; set; }
        /// <summary>Флаги доступа.</summary>
        public TAccessFlags? AccessFlags { get; set; }
        /// <summary>Строковый адрес элемента (например, путь к устройству).</summary>
        public string StrAddr { get; set; } = string.Empty;
    }

    /// <summary>Группа событий (набор кодов событий).</summary>
    public class TEventsGroup
    {
        /// <summary>Уникальный идентификатор группы.</summary>
        public int Id { get; set; }
        /// <summary>Название группы событий.</summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>Комментарий к группе.</summary>
        public string Comment { get; set; } = string.Empty;
        /// <summary>Список кодов событий, входящих в группу.</summary>
        public int[] Events { get; set; } = Array.Empty<int>();
    }

    /// <summary>Окно времени (расписание доступа).</summary>
    public class TTimeWindow
    {
        /// <summary>Уникальный идентификатор окна времени.</summary>
        public int Id { get; set; }
        /// <summary>Наименование окна времени.</summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>Календарь на весь год (base64-строка).</summary>
        public string Calendar { get; set; } = string.Empty;
        /// <summary>Список временных интервалов, входящих в окно.</summary>
        public TTimeInterval[] TimeIntervals { get; set; } = Array.Empty<TTimeInterval>();
    }

    /// <summary>Временной интервал внутри окна времени.</summary>
    public class TTimeInterval
    {
        /// <summary>Уникальный идентификатор интервала.</summary>
        public int Id { get; set; }
        /// <summary>Идентификатор окна времени, которому принадлежит интервал.</summary>
        public int TimeWindowId { get; set; }
        /// <summary>Время начала действия интервала.</summary>
        public DateTime StartTime { get; set; }
        /// <summary>Время окончания действия интервала.</summary>
        public DateTime EndTime { get; set; }
        /// <summary>Массив из 15 флагов для дней двух недель и праздника.</summary>
        public bool[] Days { get; set; } = Array.Empty<bool>();
        /// <summary>Активность на вход.</summary>
        public bool IsEnterActivity { get; set; }
        /// <summary>Активность на выход.</summary>
        public bool IsExitActivity { get; set; }
        /// <summary>Доступ по субботам.</summary>
        public bool IsAccessSaturday { get; set; }
        /// <summary>Доступ по воскресеньям.</summary>
        public bool IsAccessSunday { get; set; }
        /// <summary>Доступ в праздничные дни.</summary>
        public bool IsAccessHoliday { get; set; }
    }

    /// <summary>Элемент (полномочие) уровня доступа.</summary>
    public class TAccessLevelItem
    {
        /// <summary>Уникальный идентификатор.</summary>
        public int Id { get; set; }
        /// <summary>Тип логического объекта СКУД/ОПС (SECTION, ACCESSZONE, ACCESSPOINT, SECTIONGROUP).</summary>
        public string ItemType { get; set; } = string.Empty;
        /// <summary>Идентификатор объекта СКУД/ОПС.</summary>
        public int ItemId { get; set; }
        /// <summary>Права: для точки доступа 0-проход, 1-вход, 2-выход, 3-вход/выход; для зоны/группы зон: 1-взятие, 2-снятие, 8-вкл автоматики, 16-выкл автоматики, 32-пуск пожаротушения, 64-отмена пуска.</summary>
        public int Rights { get; set; }
        /// <summary>Идентификатор окна времени.</summary>
        public int TimeWindowId { get; set; }
        /// <summary>Режим anti-passback: 0-нет, 1-строгий, 2-временной, 3-мягкий.</summary>
        public int Antipassback { get; set; }
        /// <summary>Время разблокировки для временного anti-passback (минуты).</summary>
        public int LockTime { get; set; }
        /// <summary>Признак зонального anti-passback.</summary>
        public bool IsZonalAntipassback { get; set; }
        /// <summary>ID подтверждающего уровня доступа для подтверждения по двум лицам.</summary>
        public int DoubleConfirmationId { get; set; }
        /// <summary>ID подтверждающего уровня доступа для подтверждения по трём лицам.</summary>
        public int TripleConfirmationId { get; set; }
        /// <summary>Признак подтверждающего уровня доступа.</summary>
        public bool IsConfirming { get; set; }
        /// <summary>Подтверждение по кнопке.</summary>
        public bool IsConfirmationButton { get; set; }
        /// <summary>Дополнительный код.</summary>
        public bool IsAddCode { get; set; }
    }

    /// <summary>Уровень доступа (набор полномочий).</summary>
    public class TAccessLevel
    {
        /// <summary>Уникальный идентификатор уровня доступа.</summary>
        public int Id { get; set; }
        /// <summary>Наименование уровня доступа.</summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>Описание (комментарий).</summary>
        public string Description { get; set; } = string.Empty;
        /// <summary>Список элементов (полномочий), входящих в уровень.</summary>
        public TAccessLevelItem[] Items { get; set; } = Array.Empty<TAccessLevelItem>();
    }

    /// <summary>Зона доступа (логическая область).</summary>
    public class TAccessZone
    {
        /// <summary>Уникальный идентификатор зоны доступа.</summary>
        public int Id { get; set; }
        /// <summary>Наименование зоны доступа.</summary>
        public string Name { get; set; } = string.Empty;
    }

    /// <summary>Точка доступа (дверь, турникет и т.п.).</summary>
    public class TEntryPoint
    {
        /// <summary>Уникальный идентификатор точки доступа.</summary>
        public int Id { get; set; }
        /// <summary>Наименование точки доступа.</summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>Комментарий.</summary>
        public string Comment { get; set; } = string.Empty;
        /// <summary>Идентификатор зоны доступа на вход.</summary>
        public int EnterAccessZoneId { get; set; }
        /// <summary>Идентификатор зоны доступа на выход.</summary>
        public int ExitAccessZoneId { get; set; }
        /// <summary>Тип точки доступа: 1-однонаправленная дверь, 2-одна дверь на вход/выход, 3-турникет, 4-шлагбаум, 5-шлюз.</summary>
        public int EntryPointType { get; set; }
        /// <summary>Список идентификаторов считывателей, привязанных к точке.</summary>
        public int[] Readers { get; set; } = Array.Empty<int>();
        /// <summary>Порядковый номер (индекс).</summary>
        public int Index { get; set; }
    }

    /// <summary>Данные сотрудника (физического лица).</summary>
    public class TPersonData
    {
        /// <summary>Уникальный идентификатор сотрудника.</summary>
        public int Id { get; set; }
        /// <summary>Фамилия.</summary>
        public string LastName { get; set; } = string.Empty;
        /// <summary>Имя.</summary>
        public string FirstName { get; set; } = string.Empty;
        /// <summary>Отчество.</summary>
        public string MiddleName { get; set; } = string.Empty;
        /// <summary>Домашний адрес.</summary>
        public string Address { get; set; } = string.Empty;
        /// <summary>Дата рождения.</summary>
        public DateTime? BirthDate { get; set; }
        /// <summary>Идентификатор организации.</summary>
        public int CompanyId { get; set; }
        /// <summary>Идентификатор подразделения.</summary>
        public int DepartmentId { get; set; }
        /// <summary>Идентификатор должности.</summary>
        public int PositionId { get; set; }
        /// <summary>Наименование организации.</summary>
        public string Company { get; set; } = string.Empty;
        /// <summary>Наименование подразделения.</summary>
        public string Department { get; set; } = string.Empty;
        /// <summary>Наименование должности.</summary>
        public string Position { get; set; } = string.Empty;
        /// <summary>Табельный номер.</summary>
        public string TabNum { get; set; } = string.Empty;
        /// <summary>Фотография (BMP или JPEG).</summary>
        public byte[]? Photo { get; set; }
        /// <summary>Контактный телефон.</summary>
        public string Phone { get; set; } = string.Empty;
        /// <summary>Домашний телефон.</summary>
        public string HomePhone { get; set; } = string.Empty;
        /// <summary>Идентификатор уровня доступа (для присвоения графика работы).</summary>
        public int AccessLevelId { get; set; }
        /// <summary>Статус сотрудника: 1-владелец, 2-администратор, 3-дежурный офицер, 4-дежурный оператор, 5-хозорган, 6-служащий, 7-оператор бюро пропусков, 8-посетитель.</summary>
        public int Status { get; set; }
        /// <summary>Индекс Contact ID.</summary>
        public int ContactIdIndex { get; set; }
        /// <summary>Запрет перехода через сутки.</summary>
        public bool IsLockedDayCrossing { get; set; }
        /// <summary>Свободный график.</summary>
        public bool IsFreeSchedule { get; set; }
        /// <summary>Идентификатор сотрудника во внешней системе.</summary>
        public string ExternalId { get; set; } = string.Empty;
        /// <summary>Дополнительный идентификатор сотрудника во внешней системе.</summary>
        public string AdditionalExternalId { get; set; } = string.Empty;
        /// <summary>Признак помещения в архив.</summary>
        public bool IsInArchive { get; set; }
        /// <summary>Тип документа.</summary>
        public int DocumentType { get; set; }
        /// <summary>Номер документа.</summary>
        public string DocumentNumber { get; set; } = string.Empty;
        /// <summary>Серия документа.</summary>
        public string DocumentSerials { get; set; } = string.Empty;
        /// <summary>Дата выдачи документа.</summary>
        public DateTime? DocumentIssueDate { get; set; }
        /// <summary>Дата окончания действия документа.</summary>
        public DateTime? DocumentEndingDate { get; set; }
        /// <summary>Кем выдан документ.</summary>
        public string DocumentIsser { get; set; } = string.Empty;
        /// <summary>Код подразделения, выдавшего документ.</summary>
        public string DocumentIsserCode { get; set; } = string.Empty;
        /// <summary>Пол (0-не указан, 1-муж, 2-жен).</summary>
        public int Sex { get; set; }
        /// <summary>Место рождения.</summary>
        public string Birthplace { get; set; } = string.Empty;
        /// <summary>Список e-mail адресов (разделённые запятыми).</summary>
        public string EmailList { get; set; } = string.Empty;
        /// <summary>Дата помещения в архив.</summary>
        public DateTime? ArchivingTimeStamp { get; set; }
        /// <summary>Признак нахождения в чёрном списке.</summary>
        public bool IsInBlackList { get; set; }
        /// <summary>Признак увольнения.</summary>
        public bool IsDismissed { get; set; }
        /// <summary>Причина занесения в чёрный список.</summary>
        public string BlackListComment { get; set; } = string.Empty;
        /// <summary>Причина увольнения.</summary>
        public string DismissedComment { get; set; } = string.Empty;
        /// <summary>Дата и время последнего редактирования.</summary>
        public DateTime? ChangeTime { get; set; }
        /// <summary>ИНН.</summary>
        public string Itn { get; set; } = string.Empty;
        /// <summary>Идентификатор комнаты.</summary>
        public int RoomId { get; set; }
        /// <summary>Идентификатор группы эвакуации.</summary>
        public int ExitGroupId { get; set; }
        /// <summary>Наименование группы эвакуации.</summary>
        public string ExitGroup { get; set; } = string.Empty;
    }

    /// <summary>Данные ключа доступа (карта, PIN, биометрия и т.д.).</summary>
    public class TKeyData
    {
        /// <summary>Уникальный идентификатор ключа.</summary>
        public int Id { get; set; }
        /// <summary>Тип кода ключа: 1-пароль, 2-PIN, 3-TouchMemory, 4-Proxy, 5-автономер, 7-отпечаток пальца, 8-шаблон лица SB101, 9-шаблон ладони, 12-PIN2, 16-шаблон лица SF10/SF10T/SF50, 17-шаблон лица из фото, 18-QR-код, 19-шаблон лица SF6P.</summary>
        public int CodeType { get; set; }
        /// <summary>Тип дополнительного кода.</summary>
        public int AdditionalCodeType { get; set; }
        /// <summary>Код ключа (строка).</summary>
        public string Code { get; set; } = string.Empty;
        /// <summary>Дополнительный код.</summary>
        public string AdditionalCode { get; set; } = string.Empty;
        /// <summary>Идентификатор сотрудника-владельца.</summary>
        public int PersonId { get; set; }
        /// <summary>Уровень доступа, назначенный ключу.</summary>
        public int AccessLevelId { get; set; }
        /// <summary>Дата начала действия ключа.</summary>
        public DateTime StartDate { get; set; }
        /// <summary>Дата окончания действия ключа.</summary>
        public DateTime EndDate { get; set; }
        /// <summary>Признак блокировки ключа.</summary>
        public bool IsBlocked { get; set; }
        /// <summary>Хранить ключ в приборе.</summary>
        public bool IsStoreInDevice { get; set; }
        /// <summary>Хранить ключ в пульте C2000.</summary>
        public bool IsStoreInS2000 { get; set; }
        /// <summary>Карта в стоп-листе.</summary>
        public bool IsInStopList { get; set; }
        /// <summary>Комментарий к ключу.</summary>
        public string Comment { get; set; } = string.Empty;
        /// <summary>Логин (для паролей).</summary>
        public string Login { get; set; } = string.Empty;
    }

    /// <summary>Организация (юридическое лицо).</summary>
    public class TCompany
    {
        /// <summary>Уникальный идентификатор организации.</summary>
        public int Id { get; set; }
        /// <summary>Наименование организации.</summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>Адрес.</summary>
        public string Address { get; set; } = string.Empty;
        /// <summary>Контактный телефон.</summary>
        public string Phone { get; set; } = string.Empty;
        /// <summary>Тип компании: 1-гостевая, 2-сотрудника.</summary>
        public int CompanyType { get; set; }
    }

    /// <summary>Подразделение организации.</summary>
    public class TDepartment
    {
        /// <summary>Уникальный идентификатор подразделения.</summary>
        public int Id { get; set; }
        /// <summary>Наименование подразделения.</summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>Описание.</summary>
        public string Description { get; set; } = string.Empty;
        /// <summary>Идентификатор организации-владельца.</summary>
        public int CompanyId { get; set; }
        /// <summary>Идентификатор уровня доступа для присвоения графика.</summary>
        public int AccessLevelId { get; set; }
    }

    /// <summary>Должность.</summary>
    public class TPosition
    {
        /// <summary>Уникальный идентификатор должности.</summary>
        public int Id { get; set; }
        /// <summary>Наименование должности.</summary>
        public string Name { get; set; } = string.Empty;
    }

    /// <summary>Группа эвакуации.</summary>
    public class TExitGroup
    {
        /// <summary>Уникальный идентификатор группы эвакуации.</summary>
        public int Id { get; set; }
        /// <summary>Наименование группы.</summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>Комментарий.</summary>
        public string Comment { get; set; } = string.Empty;
    }

    /// <summary>Компьютер в системе.</summary>
    public class TComputer
    {
        /// <summary>Уникальный идентификатор компьютера.</summary>
        public int Id { get; set; }
        /// <summary>IP-адрес.</summary>
        public string Ip { get; set; } = string.Empty;
        /// <summary>Имя компьютера.</summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>Номер (порядковый).</summary>
        public int Number { get; set; }
    }

    /// <summary>COM-порт (устаревшая сущность, может не использоваться).</summary>
    public class TComPort
    {
        /// <summary>Уникальный идентификатор порта.</summary>
        public int Id { get; set; }
        /// <summary>Номер порта.</summary>
        public int Number { get; set; }
        /// <summary>Идентификатор компьютера.</summary>
        public int ComputerId { get; set; }
    }

    /// <summary>Элемент устройства (вход, выход, считыватель).</summary>
    public class TDeviceItem
    {
        /// <summary>Идентификатор элемента.</summary>
        public int Id { get; set; }
        /// <summary>Название элемента.</summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>Идентификатор устройства, которому принадлежит элемент.</summary>
        public int DeviceId { get; set; }
        /// <summary>Тип элемента: LOOP, READER, RELAY.</summary>
        public string ItemType { get; set; } = string.Empty;
        /// <summary>Адрес элемента относительно устройства.</summary>
        public int Address { get; set; }
        /// <summary>Дополнительный тип.</summary>
        public int AdditionalType { get; set; }
        /// <summary>Номер зоны Contact ID.</summary>
        public int ContactId { get; set; }
        /// <summary>Идентификатор компьютера.</summary>
        public int ComputerId { get; set; }
        /// <summary>Пользовательский номер.</summary>
        public int Number { get; set; }
    }

    /// <summary>Устройство (прибор) в системе.</summary>
    public class TDevice
    {
        /// <summary>Идентификатор устройства.</summary>
        public int Id { get; set; }
        /// <summary>Адрес устройства.</summary>
        public int Address { get; set; }
        /// <summary>Тип устройства (код).</summary>
        public int DevType { get; set; }
        /// <summary>Название устройства.</summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>Идентификатор COM-порта.</summary>
        public int ComPortId { get; set; }
        /// <summary>Идентификатор сетевого контроллера (PKU).</summary>
        public int PKUID { get; set; }
        /// <summary>Идентификатор компьютера.</summary>
        public int ComputerId { get; set; }
        /// <summary>Пользовательский номер.</summary>
        public int Number { get; set; }
        /// <summary>IP-адрес (для сетевых устройств).</summary>
        public string IpAddress { get; set; } = string.Empty;
    }

    /// <summary>Зона (раздел) охраны.</summary>
    public class TSection
    {
        /// <summary>Идентификатор зоны.</summary>
        public int Id { get; set; }
        /// <summary>Номер зоны.</summary>
        public int Number { get; set; }
        /// <summary>Название зоны.</summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>Комментарий.</summary>
        public string Comment { get; set; } = string.Empty;
        /// <summary>Идентификатор компьютера.</summary>
        public int ComputerId { get; set; }
        /// <summary>Список элементов приборов, входящих в зону.</summary>
        public TDeviceItem[] Items { get; set; } = Array.Empty<TDeviceItem>();
        /// <summary>Список ID категорий дистанционного управления.</summary>
        public int[] RemoteControlCategoriesIds { get; set; } = Array.Empty<int>();
    }

    /// <summary>Группа зон.</summary>
    public class TSectionsGroup
    {
        /// <summary>Идентификатор группы зон.</summary>
        public int Id { get; set; }
        /// <summary>Номер группы.</summary>
        public int Number { get; set; }
        /// <summary>Название группы.</summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>Комментарий.</summary>
        public string Comment { get; set; } = string.Empty;
        /// <summary>Идентификатор компьютера.</summary>
        public int ComputerId { get; set; }
        /// <summary>Список зон, входящих в группу.</summary>
        public TSection[] Items { get; set; } = Array.Empty<TSection>();
        /// <summary>Список ID категорий дистанционного управления.</summary>
        public int[] RemoteControlCategoriesIds { get; set; } = Array.Empty<int>();
    }

    /// <summary>Связь считывателя с элементом (зоной, дверью и т.д.).</summary>
    public class TReaderItem
    {
        /// <summary>Идентификатор связи.</summary>
        public int Id { get; set; }
        /// <summary>Идентификатор считывателя.</summary>
        public int ReaderId { get; set; }
        /// <summary>Идентификатор элемента.</summary>
        public int ItemId { get; set; }
        /// <summary>Тип элемента (SECTION, ACCESSZONE, ACCESSPOINT, SECTIONGROUP).</summary>
        public string ItemType { get; set; } = string.Empty;
        /// <summary>Разрешенные действия с данного считывателя (аналогично правам).</summary>
        public int Rights { get; set; }
    }

    /// <summary>Значение АЦП для элемента.</summary>
    public class TItemADCValue
    {
        /// <summary>Дата и время получения значения.</summary>
        public DateTime TimeStamp { get; set; }
        /// <summary>Идентификатор компьютера.</summary>
        public int ComputerId { get; set; }
        /// <summary>Идентификатор элемента.</summary>
        public int ItemId { get; set; }
        /// <summary>Тип элемента (LOOP, DEVICE, READER, RELAY).</summary>
        public string ItemType { get; set; } = string.Empty;
        /// <summary>Значение АЦП.</summary>
        public float Value { get; set; }
        /// <summary>Тип данных: 1-дымовые показатели, 2-сопротивление, 3-температура, 4-влажность.</summary>
        public string AdcType { get; set; } = string.Empty;
    }

    /// <summary>Сценарий управления.</summary>
    public class TScript
    {
        /// <summary>Идентификатор сценария.</summary>
        public int Id { get; set; }
        /// <summary>Название сценария.</summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>Комментарий.</summary>
        public string Comment { get; set; } = string.Empty;
    }

    /// <summary>Данные визита посетителя.</summary>
    public class TVisitData
    {
        /// <summary>Идентификатор визита.</summary>
        public int Id { get; set; }
        /// <summary>Идентификатор посетителя (сотрудника).</summary>
        public int PersonId { get; set; }
        /// <summary>Идентификатор сотрудника, к которому идёт посетитель.</summary>
        public int VisitedPersonId { get; set; }
        /// <summary>Идентификатор компании, которую посещает.</summary>
        public int VisitedCompanyId { get; set; }
        /// <summary>Идентификатор подразделения, которое посещает.</summary>
        public int VisitedDepartmentId { get; set; }
        /// <summary>Дата и время начала визита.</summary>
        public DateTime VisitDate { get; set; }
        /// <summary>Посещаемая комната.</summary>
        public string VisitedRoom { get; set; } = string.Empty;
        /// <summary>Телефон посещаемого сотрудника.</summary>
        public string VisitedPersonPhone { get; set; } = string.Empty;
        /// <summary>Цель визита.</summary>
        public string VisitPurpose { get; set; } = string.Empty;
        /// <summary>Идентификатор обезличенного сотрудника (шаблона).</summary>
        public int ImpersonalPersonId { get; set; }
        /// <summary>Правило управления доступом (битовая маска).</summary>
        public int AccessControlRule { get; set; }
        /// <summary>Дата и время окончания визита.</summary>
        public DateTime VisitEndDateTime { get; set; }
        /// <summary>Идентификатор сотрудника, проводившего инструктаж.</summary>
        public int InstructingPersonId { get; set; }
        /// <summary>Марка автомобиля.</summary>
        public string CarName { get; set; } = string.Empty;
        /// <summary>Номер автомобиля.</summary>
        public string CarNumber { get; set; } = string.Empty;
        /// <summary>Цвет автомобиля.</summary>
        public string CarColor { get; set; } = string.Empty;
        /// <summary>Признак оставления автомобиля на ночь.</summary>
        public bool IsCarOvernight { get; set; }
    }

    /// <summary>Данные автомобиля.</summary>
    public class TCarData
    {
        /// <summary>Идентификатор автомобиля.</summary>
        public int Id { get; set; }
        /// <summary>Модель.</summary>
        public string Model { get; set; } = string.Empty;
        /// <summary>Цвет.</summary>
        public string Color { get; set; } = string.Empty;
        /// <summary>Государственный номер.</summary>
        public string Number { get; set; } = string.Empty;
        /// <summary>VIN-код.</summary>
        public string Vin { get; set; } = string.Empty;
        /// <summary>Пользовательский номер.</summary>
        public int UserIndex { get; set; }
    }

    /// <summary>Пользовательское поле сотрудника.</summary>
    public class TPersonCustomField
    {
        /// <summary>Идентификатор поля.</summary>
        public int Id { get; set; }
        /// <summary>Название поля.</summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>Значение поля.</summary>
        public string Value { get; set; } = string.Empty;
    }

    /// <summary>Тип уважительной причины отсутствия.</summary>
    public class TAbsenceReasonType
    {
        /// <summary>Идентификатор типа.</summary>
        public int Id { get; set; }
        /// <summary>Наименование причины.</summary>
        public string Name { get; set; } = string.Empty;
    }

    /// <summary>Уважительная причина отсутствия сотрудника.</summary>
    public class TAbsenceReason
    {
        /// <summary>Идентификатор причины.</summary>
        public int Id { get; set; }
        /// <summary>Идентификатор сотрудника.</summary>
        public int PersonId { get; set; }
        /// <summary>Идентификатор типа причины.</summary>
        public int AbsenceReasonTypeId { get; set; }
        /// <summary>Дата начала.</summary>
        public DateTime StartDate { get; set; }
        /// <summary>Дата окончания.</summary>
        public DateTime EndDate { get; set; }
        /// <summary>Комментарий.</summary>
        public string Comment { get; set; } = string.Empty;
    }

    /// <summary>Внешнее событие (для добавления в журнал).</summary>
    public class TExternalEvent
    {
        /// <summary>Идентификатор (0 при создании).</summary>
        public int Id { get; set; }
        /// <summary>Идентификатор элемента.</summary>
        public int ItemId { get; set; }
        /// <summary>Тип элемента.</summary>
        public string ItemType { get; set; } = string.Empty;
        /// <summary>Код события.</summary>
        public int Event { get; set; }
        /// <summary>Время события.</summary>
        public DateTime Timestamp { get; set; }
        /// <summary>Идентификатор сотрудника.</summary>
        public int PersonId { get; set; }
        /// <summary>Идентификатор ключа.</summary>
        public int KeyId { get; set; }
        /// <summary>Текст события.</summary>
        public string Text { get; set; } = string.Empty;
        /// <summary>Направление прохода: 0-проход, 1-вход, 2-выход.</summary>
        public int AccessMode { get; set; }
    }

    /// <summary>Канал распознавания (биометрический).</summary>
    public class TRecognitionChannel
    {
        /// <summary>Идентификатор канала.</summary>
        public int Id { get; set; }
        /// <summary>Название канала.</summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>Идентификатор устройства.</summary>
        public int DeviceId { get; set; }
        /// <summary>Номер канала.</summary>
        public int ChannelNumber { get; set; }
        /// <summary>Тип канала.</summary>
        public string ChannelType { get; set; } = string.Empty;
    }

    /// <summary>Комната (помещение).</summary>
    public class TRoom
    {
        /// <summary>Идентификатор комнаты.</summary>
        public int Id { get; set; }
        /// <summary>Название комнаты.</summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>Описание.</summary>
        public string Description { get; set; } = string.Empty;
        /// <summary>Идентификатор организации.</summary>
        public int CompanyId { get; set; }
        /// <summary>Идентификатор подразделения.</summary>
        public int DepartmentId { get; set; }
    }

    /// <summary>Элемент системы с информацией о состоянии и правах.</summary>
    public class TItem
    {
        /// <summary>Тип элемента.</summary>
        public string ItemType { get; set; } = string.Empty;
        /// <summary>Идентификатор элемента.</summary>
        public int ItemId { get; set; }
        /// <summary>Права текущего пользователя на элемент.</summary>
        public int Rights { get; set; }
        /// <summary>Состояние элемента (код).</summary>
        public int State { get; set; }
        /// <summary>Идентификатор компьютера.</summary>
        public int ComputerId { get; set; }
        /// <summary>Идентификатор хозоргана, изменившего состояние.</summary>
        public int OwnerId { get; set; }
        /// <summary>Время последнего изменения состояния.</summary>
        public DateTime? Timestamp { get; set; }
    }

    /// <summary>Запись журнала изменений БД.</summary>
    public class TDbChangeLogItem
    {
        /// <summary>Идентификатор записи.</summary>
        public int Id { get; set; }
        /// <summary>Время изменения.</summary>
        public DateTime TimeStamp { get; set; }
        /// <summary>Выполненная операция: 0-добавление, 1-изменение, 2-удаление.</summary>
        public int Operation { get; set; }
        /// <summary>Идентификатор записи, над которой выполнена операция.</summary>
        public int ValueId { get; set; }
        /// <summary>Идентификатор оператора.</summary>
        public int OperatorId { get; set; }
        /// <summary>Номер события об изменении.</summary>
        public int Number { get; set; }
        /// <summary>Данные в формате XML.</summary>
        public string XmlData { get; set; } = string.Empty;
    }

    // =====================================================================
    //  2. ПРОСТОЙ КЭШ
    // =====================================================================

    /// <summary>Внутренний элемент кэша.</summary>
    internal class CacheItem
    {
        public object? Value { get; set; }
        public DateTime ExpiryTime { get; set; }
    }

    /// <summary>Простой кэш в памяти с автоматической очисткой.</summary>
    public class SimpleMemoryCache : IDisposable
    {
        private readonly Dictionary<string, CacheItem> _cache = new Dictionary<string, CacheItem>();
        private readonly Timer? _cleanupTimer;
        private readonly int _cleanupIntervalMs;
        private readonly object _lock = new object();

        /// <summary>Инициализирует новый экземпляр кэша с заданным интервалом очистки.</summary>
        /// <param name="cleanupIntervalSeconds">Интервал очистки в секундах.</param>
        public SimpleMemoryCache(int cleanupIntervalSeconds = 60)
        {
            _cleanupIntervalMs = cleanupIntervalSeconds * 1000;
            _cleanupTimer = new Timer(Cleanup, null, _cleanupIntervalMs, _cleanupIntervalMs);
        }

        /// <summary>Сохраняет значение в кэше с указанным сроком действия.</summary>
        /// <param name="key">Ключ.</param>
        /// <param name="value">Значение.</param>
        /// <param name="absoluteExpiration">Абсолютное время истечения срока (по умолчанию 5 минут).</param>
        public void Set(string key, object value, TimeSpan? absoluteExpiration = null)
        {
            var expiry = absoluteExpiration.HasValue
                ? DateTime.UtcNow.Add(absoluteExpiration.Value)
                : DateTime.UtcNow.AddMinutes(5);
            lock (_lock)
            {
                _cache[key] = new CacheItem { Value = value, ExpiryTime = expiry };
            }
        }

        /// <summary>Пытается получить значение из кэша.</summary>
        /// <typeparam name="T">Тип значения.</typeparam>
        /// <param name="key">Ключ.</param>
        /// <param name="value">Возвращаемое значение (если найдено).</param>
        /// <returns>true, если значение найдено и не истекло.</returns>
        public bool TryGet<T>(string key, [MaybeNullWhen(false)] out T value)
        {
            lock (_lock)
            {
                if (_cache.TryGetValue(key, out var item) && item.ExpiryTime > DateTime.UtcNow && item.Value is T typed)
                {
                    value = typed;
                    return true;
                }
                value = default;
                return false;
            }
        }

        /// <summary>Удаляет элемент по ключу.</summary>
        /// <param name="key">Ключ.</param>
        public void Remove(string key) { lock (_lock) _cache.Remove(key); }

        /// <summary>Очищает весь кэш.</summary>
        public void Clear() { lock (_lock) _cache.Clear(); }

        private void Cleanup(object? state)
        {
            lock (_lock)
            {
                var now = DateTime.UtcNow;
                var expiredKeys = _cache.Where(kv => kv.Value.ExpiryTime <= now).Select(kv => kv.Key).ToList();
                foreach (var key in expiredKeys) _cache.Remove(key);
            }
        }

        /// <summary>Освобождает ресурсы.</summary>
        public void Dispose() { _cleanupTimer?.Dispose(); }
    }

    // =====================================================================
    //  3. ЛОГГЕР
    // =====================================================================

    /// <summary>Интерфейс для логирования.</summary>
    public interface IOrionProLogger
    {
        /// <summary>Информационное сообщение.</summary>
        void LogInformation(string message);
        /// <summary>Предупреждение.</summary>
        void LogWarning(string message);
        /// <summary>Сообщение об ошибке.</summary>
        void LogError(string message);
        /// <summary>Сообщение об ошибке с исключением.</summary>
        void LogError(Exception ex, string message);
        /// <summary>Отладочное сообщение.</summary>
        void LogDebug(string message);
    }

    /// <summary>Реализация логгера, которая ничего не делает.</summary>
    public class NullOrionProLogger : IOrionProLogger
    {
        public void LogInformation(string message) { }
        public void LogWarning(string message) { }
        public void LogError(string message) { }
        public void LogError(Exception ex, string message) { }
        public void LogDebug(string message) { }
    }

    // =====================================================================
    //  4. АРГУМЕНТЫ СОБЫТИЯ ПРОГРЕССА
    // =====================================================================

    /// <summary>Аргументы события прогресса при предзагрузке данных.</summary>
    public class CacheProgressEventArgs : EventArgs
    {
        /// <summary>Текущая загружаемая коллекция.</summary>
        public string? CurrentCollection { get; set; }
        /// <summary>Количество завершённых коллекций.</summary>
        public int CompletedCount { get; set; }
        /// <summary>Общее количество коллекций.</summary>
        public int TotalCount { get; set; }
        /// <summary>Процент завершения.</summary>
        public int PercentComplete => TotalCount > 0 ? (int)((double)CompletedCount / TotalCount * 100) : 0;
        /// <summary>Текущее сообщение о статусе.</summary>
        public string? StatusMessage { get; set; }
    }

    // =====================================================================
    //  5. КОНФИГУРАЦИЯ
    // =====================================================================

    /// <summary>Настройки клиента Orion Pro.</summary>
    public class OrionProClientOptions
    {
        /// <summary>Базовый URL модуля интеграции (например, http://127.0.0.1:8090).</summary>
        public string BaseUrl { get; set; } = "http://127.0.0.1:8090";
        /// <summary>Включить демо-режим (без реальных запросов).</summary>
        public bool IsDemoMode { get; set; } = false;
        /// <summary>Время жизни кэша в секундах (по умолчанию 300).</summary>
        public int CacheDurationSeconds { get; set; } = 300;
        /// <summary>Таймаут HTTP-запросов.</summary>
        public TimeSpan Timeout { get; set; } = TimeSpan.FromMinutes(5);
        /// <summary>Путь JSON-RPC (по умолчанию "/jsonrpc/iorionpro").</summary>
        public string JsonRpcPath { get; set; } = "/jsonrpc/iorionpro";
        /// <summary>Логин для автоматической авторизации (удалённое управление).</summary>
        public string? DefaultLogin { get; set; }
        /// <summary>MD5-хеш пароля.</summary>
        public string? DefaultMd5Password { get; set; }
        /// <summary>Автоматически продлевать токен.</summary>
        public bool AutoRefreshToken { get; set; } = true;
        /// <summary>Максимальное число повторных попыток при ошибках.</summary>
        public int MaxRetryAttempts { get; set; } = 3;
        /// <summary>Начальная задержка между попытками (мс).</summary>
        public int RetryDelayMilliseconds { get; set; } = 200;
        /// <summary>Запускать предзагрузку данных при создании клиента.</summary>
        public bool PreloadCacheOnStart { get; set; } = false;
        /// <summary>Путь к файлу для сохранения/загрузки кэша.</summary>
        public string CacheFilePath { get; set; } = "orion_cache.json";
        /// <summary>Загружать кэш из файла при старте (в демо-режиме).</summary>
        public bool LoadCacheFromFileOnStart { get; set; } = false;
        /// <summary>Сохранять кэш в файл при вызове ShutdownAsync.</summary>
        public bool SaveCacheOnDispose { get; set; } = false;
    }

    // =====================================================================
    //  6. ИНТЕРФЕЙСЫ (полные с XML-документацией)
    // =====================================================================

    /// <summary>Системные методы (информация о сервисе, типы элементов, события и группы).</summary>
    public interface ISystemService
    {
        /// <summary>Проверка доступности модуля интеграции.</summary>
        /// <returns>Всегда возвращает true при успешном подключении.</returns>
        Task<TOperationResult<bool>> GetReplServiceAsync(CancellationToken ct = default);

        /// <summary>Получение информации о модуле интеграции.</summary>
        /// <returns>Информация о сервисе.</returns>
        Task<TOperationResult<TServiceInfo>> GetServiceInfoAsync(CancellationToken ct = default);

        /// <summary>Получение списка подтипов элемента для указанного типа.</summary>
        /// <param name="itemType">Тип элемента (например, "LOOP").</param>
        /// <param name="token">Токен авторизации (если требуется).</param>
        /// <returns>Список информации о подтипах.</returns>
        Task<TOperationResult<TItemTypeInfo[]>> GetAdditionalTypesForItemTypeAsync(string itemType, string? token = null, CancellationToken ct = default);

        /// <summary>Получение списка типов событий.</summary>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Список типов событий.</returns>
        Task<TOperationResult<TEventType[]>> GetEventTypesAsync(string? token = null, CancellationToken ct = default);

        /// <summary>Получение списка возможных типов событий для типа элемента.</summary>
        /// <param name="itemType">Тип элемента.</param>
        /// <param name="additionalType">Подтип.</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Список типов событий.</returns>
        Task<TOperationResult<TEventType[]>> GetEventTypesForItemTypeAsync(string itemType, int additionalType, string? token = null, CancellationToken ct = default);

        /// <summary>Получение списка групп событий.</summary>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Список групп событий.</returns>
        Task<TOperationResult<TEventsGroup[]>> GetEventsGroupsAsync(string? token = null, CancellationToken ct = default);

        /// <summary>Получение группы событий по её идентификатору.</summary>
        /// <param name="id">Идентификатор группы.</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Группа событий.</returns>
        Task<TOperationResult<TEventsGroup>> GetEventsGroupByIdAsync(int id, string? token = null, CancellationToken ct = default);

        /// <summary>Получение списка групп событий по коду события.</summary>
        /// <param name="eventTypeId">Идентификатор типа события.</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Список групп событий.</returns>
        Task<TOperationResult<TEventsGroup[]>> GetEventsGroupsByEventTypeIdAsync(int eventTypeId, string? token = null, CancellationToken ct = default);
    }

    /// <summary>Методы работы с событиями и подписками.</summary>
    public interface IEventService
    {
        /// <summary>Получение событий с фильтрацией и пагинацией.</summary>
        /// <param name="beginTime">Начало временного интервала.</param>
        /// <param name="endTime">Конец временного интервала.</param>
        /// <param name="eventTypes">Фильтр по типам событий.</param>
        /// <param name="offset">Смещение.</param>
        /// <param name="count">Количество записей.</param>
        /// <param name="persons">Фильтр по сотрудникам.</param>
        /// <param name="entryPoints">Фильтр по точкам доступа.</param>
        /// <param name="sections">Фильтр по зонам.</param>
        /// <param name="sectionsGroups">Фильтр по группам зон.</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Список событий.</returns>
        Task<TOperationResult<TEvent[]>> GetEventsAsync(DateTime? beginTime = null, DateTime? endTime = null, int[]? eventTypes = null, int offset = 0, int count = 0, TPersonData[]? persons = null, TEntryPoint[]? entryPoints = null, TSection[]? sections = null, TSectionsGroup[]? sectionsGroups = null, string? token = null, CancellationToken ct = default);

        /// <summary>Получение количества событий по фильтру.</summary>
        /// <returns>Количество событий.</returns>
        Task<TOperationResult<int>> GetEventsCountAsync(DateTime? beginTime = null, DateTime? endTime = null, int[]? eventTypes = null, TPersonData[]? persons = null, TEntryPoint[]? entryPoints = null, TSection[]? sections = null, TSectionsGroup[]? sectionsGroups = null, string? token = null, CancellationToken ct = default);

        /// <summary>Получение событий, начиная с указанного ID.</summary>
        /// <param name="id">Начальный идентификатор события.</param>
        /// <param name="eventTypes">Фильтр по типам.</param>
        /// <param name="persons">Фильтр по сотрудникам.</param>
        /// <param name="entryPoints">Фильтр по точкам доступа.</param>
        /// <param name="sections">Фильтр по зонам.</param>
        /// <param name="sectionsGroups">Фильтр по группам зон.</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Список событий.</returns>
        Task<TOperationResult<TEvent[]>> GetEventsFromIdAsync(int id, int[]? eventTypes = null, TPersonData[]? persons = null, TEntryPoint[]? entryPoints = null, TSection[]? sections = null, TSectionsGroup[]? sectionsGroups = null, string? token = null, CancellationToken ct = default);

        /// <summary>Подписка на получение событий через callback.</summary>
        /// <param name="callbackUrl">URL для обратного вызова.</param>
        /// <param name="jsonRpcMethodName">Имя метода JSON-RPC для вызова.</param>
        /// <param name="eventTypes">Фильтр по типам событий.</param>
        /// <param name="persons">Фильтр по сотрудникам.</param>
        /// <param name="entryPoints">Фильтр по точкам доступа.</param>
        /// <param name="sections">Фильтр по зонам.</param>
        /// <param name="sectionsGroups">Фильтр по группам зон.</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Токен подписки.</returns>
        Task<TOperationResult<string>> SubscribeEventsAsync(string callbackUrl, string jsonRpcMethodName, TEventType[]? eventTypes = null, TPersonData[]? persons = null, TEntryPoint[]? entryPoints = null, TSection[]? sections = null, TSectionsGroup[]? sectionsGroups = null, string? token = null, CancellationToken ct = default);

        /// <summary>Проверка активности подписки на события.</summary>
        /// <param name="subscriberToken">Токен подписки.</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>true, если подписка активна.</returns>
        Task<TOperationResult<bool>> CheckEventSubscriptionAsync(string subscriberToken, string? token = null, CancellationToken ct = default);

        /// <summary>Отписка от событий.</summary>
        /// <param name="subscriberToken">Токен подписки.</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>true при успехе.</returns>
        Task<TOperationResult<bool>> UnsubscribeEventsAsync(string subscriberToken, string? token = null, CancellationToken ct = default);

        /// <summary>Подписка на изменения состояний элементов.</summary>
        /// <param name="callbackUrl">URL для обратного вызова.</param>
        /// <param name="jsonRpcMethodName">Имя метода JSON-RPC.</param>
        /// <param name="items">Фильтр по элементам.</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Токен подписки.</returns>
        Task<TOperationResult<string>> SubscribeStatesAsync(string callbackUrl, string jsonRpcMethodName, TItem[]? items = null, string? token = null, CancellationToken ct = default);

        /// <summary>Проверка активности подписки на состояния.</summary>
        /// <param name="subscriberToken">Токен подписки.</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>true, если подписка активна.</returns>
        Task<TOperationResult<bool>> CheckStatesSubscriptionAsync(string subscriberToken, string? token = null, CancellationToken ct = default);

        /// <summary>Отписка от состояний.</summary>
        /// <param name="subscriberToken">Токен подписки.</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>true при успехе.</returns>
        Task<TOperationResult<bool>> UnsubscribeStatesAsync(string subscriberToken, string? token = null, CancellationToken ct = default);

        /// <summary>Добавление внешнего события в журнал.</summary>
        /// <param name="externalEvent">Внешнее событие.</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Добавленное событие с присвоенным ID.</returns>
        Task<TOperationResult<TExternalEvent>> AddExternalEventAsync(TExternalEvent externalEvent, string? token = null, CancellationToken ct = default);

        /// <summary>Асинхронный поток для постраничного получения всех событий.</summary>
        IAsyncEnumerable<TEvent> GetAllEventsAsync(DateTime? beginTime = null, DateTime? endTime = null, int[]? eventTypes = null, TPersonData[]? persons = null, TEntryPoint[]? entryPoints = null, TSection[]? sections = null, TSectionsGroup[]? sectionsGroups = null, string? token = null, int pageSize = 100, CancellationToken ct = default);
    }

    /// <summary>Методы управления сотрудниками и ключами.</summary>
    public interface IPersonService
    {
        /// <summary>Программирование сотрудника и ключа с использованием уровня доступа.</summary>
        /// <param name="cardNo">Код ключа.</param>
        /// <param name="personData">Данные сотрудника.</param>
        /// <param name="accessLevels">Уровни доступа.</param>
        /// <param name="dateBegin">Начало действия ключа.</param>
        /// <param name="dateEnd">Окончание действия ключа.</param>
        /// <param name="token">Токен авторизации.</param>
        /// <param name="codeType">Тип кода ключа (если не указан, будет определён автоматически).</param>
        /// <returns>Данные созданного сотрудника.</returns>
        Task<TOperationResult<TPersonData>> PutPassWithAccLevelsAsync(string cardNo, TPersonData personData, TAccessLevel[] accessLevels, DateTime dateBegin, DateTime dateEnd, string? token = null, int? codeType = null, CancellationToken ct = default);

        /// <summary>Программирование сотрудника и ключа с использованием точек и зон доступа.</summary>
        /// <param name="cardNo">Код ключа.</param>
        /// <param name="personData">Данные сотрудника.</param>
        /// <param name="entryPoints">Точки доступа.</param>
        /// <param name="accessZones">Зоны доступа.</param>
        /// <param name="dateBegin">Начало действия ключа.</param>
        /// <param name="dateEnd">Окончание действия ключа.</param>
        /// <param name="timeBegin">Начало временного интервала.</param>
        /// <param name="timeEnd">Конец временного интервала.</param>
        /// <param name="accessSaturday">Доступ по субботам.</param>
        /// <param name="accessSunday">Доступ по воскресеньям.</param>
        /// <param name="accessHoliday">Доступ в праздники.</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Данные созданного сотрудника.</returns>
        Task<TOperationResult<TPersonData>> PutPassWithEntryPointsAsync(string cardNo, TPersonData personData, TEntryPoint[] entryPoints, TAccessZone[] accessZones, DateTime dateBegin, DateTime dateEnd, DateTime timeBegin, DateTime timeEnd, bool accessSaturday, bool accessSunday, bool accessHoliday, string? token = null, CancellationToken ct = default);

        /// <summary>Блокировка/разблокировка ключа.</summary>
        /// <param name="cardNo">Код ключа.</param>
        /// <param name="blocked">true - блокировка, false - разблокировка.</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Код ключа.</returns>
        Task<TOperationResult<string>> BlockPassAsync(string cardNo, bool blocked, string? token = null, CancellationToken ct = default);

        /// <summary>Блокировка/разблокировка всех ключей сотрудника.</summary>
        /// <param name="personData">Данные сотрудника.</param>
        /// <param name="blocked">true - блокировка, false - разблокировка.</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Список кодов ключей.</returns>
        Task<TOperationResult<string[]>> BlockPersonAsync(TPersonData personData, bool blocked, string? token = null, CancellationToken ct = default);

        /// <summary>Блокировка/разблокировка сотрудника по одному из его ключей.</summary>
        /// <param name="cardNo">Код ключа.</param>
        /// <param name="blocked">true - блокировка.</param>
        /// <param name="codeType">Тип кода ключа.</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Список кодов ключей.</returns>
        Task<TOperationResult<string[]>> BlockPersonByPassAsync(string cardNo, bool blocked, int? codeType = null, string? token = null, CancellationToken ct = default);

        /// <summary>Удаление ключа.</summary>
        /// <param name="cardNo">Код ключа.</param>
        /// <param name="codeType">Тип кода.</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Код удалённого ключа.</returns>
        Task<TOperationResult<string>> DeletePassAsync(string cardNo, int? codeType = null, string? token = null, CancellationToken ct = default);

        /// <summary>Получение списка сотрудников (с пагинацией).</summary>
        /// <param name="withoutPhoto">Не возвращать фото.</param>
        /// <param name="offset">Смещение.</param>
        /// <param name="count">Количество записей.</param>
        /// <param name="filter">Фильтр в формате "fieldName=fieldValue".</param>
        /// <param name="isEmployees">Только сотрудники (не посетители).</param>
        /// <param name="isVisitors">Только посетители.</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Список сотрудников.</returns>
        Task<TOperationResult<TPersonData[]>> GetPersonsAsync(bool withoutPhoto = false, int offset = 0, int count = 0, string[]? filter = null, bool isEmployees = false, bool isVisitors = false, string? token = null, CancellationToken ct = default);

        /// <summary>Получение количества сотрудников с учётом фильтра.</summary>
        /// <param name="filter">Фильтр.</param>
        /// <param name="isEmployees">Только сотрудники.</param>
        /// <param name="isVisitors">Только посетители.</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Количество.</returns>
        Task<TOperationResult<int>> GetPersonsCountAsync(string[]? filter = null, bool isEmployees = false, bool isVisitors = false, string? token = null, CancellationToken ct = default);

        /// <summary>Поиск сотрудников по набору групп условий.</summary>
        /// <param name="filters">Массив групп фильтров.</param>
        /// <param name="withoutPhoto">Не возвращать фото.</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Список найденных сотрудников.</returns>
        Task<TOperationResult<TPersonData[]>> SearchPersonsAsync(string[][] filters, bool withoutPhoto = false, string? token = null, CancellationToken ct = default);

        /// <summary>Добавление нового сотрудника.</summary>
        /// <param name="personData">Данные сотрудника.</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Добавленный сотрудник с присвоенным ID.</returns>
        Task<TOperationResult<TPersonData>> AddPersonAsync(TPersonData personData, string? token = null, CancellationToken ct = default);

        /// <summary>Обновление данных сотрудника.</summary>
        /// <param name="personData">Данные сотрудника (с заполненным ID).</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Обновлённые данные.</returns>
        Task<TOperationResult<TPersonData>> UpdatePersonAsync(TPersonData personData, string? token = null, CancellationToken ct = default);

        /// <summary>Удаление сотрудника и всех его ключей.</summary>
        /// <param name="personData">Данные сотрудника (с ID).</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Список удалённых ключей.</returns>
        Task<TOperationResult<string[]>> DeletePersonAsync(TPersonData personData, string? token = null, CancellationToken ct = default);

        /// <summary>Удаление сотрудника по одному из его ключей.</summary>
        /// <param name="cardNo">Код ключа.</param>
        /// <param name="codeType">Тип кода.</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Список удалённых ключей.</returns>
        Task<TOperationResult<string[]>> DeletePersonByPassAsync(string cardNo, int? codeType = null, string? token = null, CancellationToken ct = default);

        /// <summary>Получение списка кодов ключей сотрудника.</summary>
        /// <param name="personData">Сотрудник.</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Список кодов.</returns>
        Task<TOperationResult<string[]>> GetPersonPassListAsync(TPersonData personData, string? token = null, CancellationToken ct = default);

        /// <summary>Получение списка ключей сотрудника по одному из его ключей.</summary>
        /// <param name="cardNo">Код ключа.</param>
        /// <param name="codeType">Тип кода.</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Список кодов.</returns>
        Task<TOperationResult<string[]>> GetPersonPassListByPassAsync(string cardNo, int? codeType = null, string? token = null, CancellationToken ct = default);

        /// <summary>Получение сотрудника по ID.</summary>
        /// <param name="id">ID сотрудника.</param>
        /// <param name="withoutPhoto">Не возвращать фото.</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Данные сотрудника.</returns>
        Task<TOperationResult<TPersonData>> GetPersonByIdAsync(int id, bool withoutPhoto = false, string? token = null, CancellationToken ct = default);

        /// <summary>Получение сотрудника по коду ключа.</summary>
        /// <param name="cardNo">Код ключа.</param>
        /// <param name="withoutPhoto">Не возвращать фото.</param>
        /// <param name="codeType">Тип кода.</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Данные сотрудника.</returns>
        Task<TOperationResult<TPersonData>> GetPersonByPassAsync(string cardNo, bool withoutPhoto = false, int? codeType = null, string? token = null, CancellationToken ct = default);

        /// <summary>Получение сотрудника по внешнему идентификатору.</summary>
        /// <param name="externalId">Внешний ID.</param>
        /// <param name="withoutPhoto">Не возвращать фото.</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Данные сотрудника.</returns>
        Task<TOperationResult<TPersonData>> GetPersonByExternalIdAsync(string externalId, bool withoutPhoto = false, string? token = null, CancellationToken ct = default);

        /// <summary>Получение сотрудника по дополнительному внешнему ID.</summary>
        /// <param name="additionalExternalId">Дополнительный внешний ID.</param>
        /// <param name="withoutPhoto">Не возвращать фото.</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Данные сотрудника.</returns>
        Task<TOperationResult<TPersonData>> GetPersonByAdditionalExternalIdAsync(string additionalExternalId, bool withoutPhoto = false, string? token = null, CancellationToken ct = default);

        /// <summary>Получение сотрудника по табельному номеру.</summary>
        /// <param name="tabNum">Табельный номер.</param>
        /// <param name="withoutPhoto">Не возвращать фото.</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Данные сотрудника.</returns>
        Task<TOperationResult<TPersonData>> GetPersonByTabNumberAsync(string tabNum, bool withoutPhoto = false, string? token = null, CancellationToken ct = default);

        /// <summary>Получение сотрудников с пустым списком ключей.</summary>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Список сотрудников.</returns>
        Task<TOperationResult<TPersonData[]>> GetPersonsWithEmptyPassListAsync(string? token = null, CancellationToken ct = default);

        /// <summary>Получение сотрудников, имеющих доступ к указанной точке доступа.</summary>
        /// <param name="entryPoint">Точка доступа.</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Список сотрудников.</returns>
        Task<TOperationResult<TPersonData[]>> GetPersonsForEntryPointAsync(TEntryPoint entryPoint, string? token = null, CancellationToken ct = default);

        /// <summary>Добавление/удаление сотрудника в/из стоп-листа.</summary>
        /// <param name="personData">Сотрудник.</param>
        /// <param name="stop">true - добавить в стоп-лист.</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Список ключей, затронутых операцией.</returns>
        Task<TOperationResult<string>> StopPersonAsync(TPersonData personData, bool stop, string? token = null, CancellationToken ct = default);

        /// <summary>Добавление/удаление сотрудника по его ключу.</summary>
        /// <param name="cardNo">Код ключа.</param>
        /// <param name="stop">true - добавить в стоп-лист.</param>
        /// <param name="codeType">Тип кода.</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Список ключей.</returns>
        Task<TOperationResult<string>> StopPersonByPassAsync(string cardNo, bool stop, int? codeType = null, string? token = null, CancellationToken ct = default);

        /// <summary>Получение пользовательских полей сотрудника.</summary>
        /// <param name="personId">ID сотрудника.</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Список полей.</returns>
        Task<TOperationResult<TPersonCustomField[]>> GetPersonCustomFieldsAsync(int personId, string? token = null, CancellationToken ct = default);

        /// <summary>Редактирование значения пользовательского поля.</summary>
        /// <param name="personId">ID сотрудника.</param>
        /// <param name="field">Поле с новым значением.</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Обновлённое поле.</returns>
        Task<TOperationResult<TPersonCustomField>> SetPersonCustomFieldValueAsync(int personId, TPersonCustomField field, string? token = null, CancellationToken ct = default);

        /// <summary>Получение причин отсутствия сотрудника.</summary>
        /// <param name="person">Сотрудник.</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Список причин.</returns>
        Task<TOperationResult<TAbsenceReason[]>> GetAbsenceReasonsAsync(TPersonData person, string? token = null, CancellationToken ct = default);

        /// <summary>Добавление причины отсутствия.</summary>
        /// <param name="absenceReason">Причина.</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Добавленная причина.</returns>
        Task<TOperationResult<TAbsenceReason>> AddAbsenceReasonAsync(TAbsenceReason absenceReason, string? token = null, CancellationToken ct = default);

        /// <summary>Удаление причины отсутствия.</summary>
        /// <param name="absenceReason">Причина (с ID).</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Удалённая причина.</returns>
        Task<TOperationResult<TAbsenceReason>> DeleteAbsenceReasonAsync(TAbsenceReason absenceReason, string? token = null, CancellationToken ct = default);

        /// <summary>Асинхронный поток для постраничного получения всех сотрудников.</summary>
        IAsyncEnumerable<TPersonData> GetAllPersonsAsync(bool withoutPhoto = false, string[]? filter = null, bool isEmployees = false, bool isVisitors = false, string? token = null, int pageSize = 100, CancellationToken ct = default);
    }

    /// <summary>Методы управления доступом: уровни, зоны, точки, окна времени, ключи.</summary>
    public interface IAccessControlService
    {
        /// <summary>Получение списка уровней доступа.</summary>
        Task<TOperationResult<TAccessLevel[]>> GetAccessLevelsAsync(int offset = 0, int count = 0, string? token = null, CancellationToken ct = default);

        /// <summary>Количество уровней доступа.</summary>
        Task<TOperationResult<int>> GetAccessLevelsCountAsync(string? token = null, CancellationToken ct = default);

        /// <summary>Получение уровня доступа по ID.</summary>
        Task<TOperationResult<TAccessLevel>> GetAccessLevelByIdAsync(int id, string? token = null, CancellationToken ct = default);

        /// <summary>Получение списка зон доступа.</summary>
        Task<TOperationResult<TAccessZone[]>> GetAccessZonesAsync(string? token = null, CancellationToken ct = default);

        /// <summary>Получение списка точек доступа (дверей).</summary>
        Task<TOperationResult<TEntryPoint[]>> GetEntryPointsAsync(int offset = 0, int count = 0, string? token = null, CancellationToken ct = default);

        /// <summary>Количество точек доступа.</summary>
        Task<TOperationResult<int>> GetEntryPointsCountAsync(string? token = null, CancellationToken ct = default);

        /// <summary>Получение точки доступа по ID.</summary>
        Task<TOperationResult<TEntryPoint>> GetEntryPointByIdAsync(int id, string? token = null, CancellationToken ct = default);

        /// <summary>Создание уровня доступа.</summary>
        Task<TOperationResult<TAccessLevel>> CreateAccessLevelAsync(TAccessLevel accessLevel, string? token = null, CancellationToken ct = default);

        /// <summary>Редактирование уровня доступа.</summary>
        Task<TOperationResult<TAccessLevel>> EditAccessLevelAsync(TAccessLevel accessLevel, string? token = null, CancellationToken ct = default);

        /// <summary>Удаление уровня доступа.</summary>
        Task<TOperationResult<TAccessLevel>> DeleteAccessLevelAsync(TAccessLevel accessLevel, string? token = null, CancellationToken ct = default);

        /// <summary>Добавление элемента (полномочия) в уровень доступа.</summary>
        Task<TOperationResult<TAccessLevelItem>> AddAccessLevelItemAsync(TAccessLevel accessLevel, TAccessLevelItem item, string? token = null, CancellationToken ct = default);

        /// <summary>Редактирование элемента уровня доступа.</summary>
        Task<TOperationResult<TAccessLevelItem>> EditAccessLevelItemAsync(TAccessLevelItem item, string? token = null, CancellationToken ct = default);

        /// <summary>Удаление элемента уровня доступа.</summary>
        Task<TOperationResult<bool>> DeleteAccessLevelItemAsync(TAccessLevelItem item, string? token = null, CancellationToken ct = default);

        /// <summary>Создание окна времени.</summary>
        Task<TOperationResult<TTimeWindow>> CreateTimeWindowAsync(TTimeWindow timeWindow, string? token = null, CancellationToken ct = default);

        /// <summary>Получение окна времени по ID.</summary>
        Task<TOperationResult<TTimeWindow>> GetTimeWindowByIdAsync(int id, string? token = null, CancellationToken ct = default);

        /// <summary>Удаление окна времени.</summary>
        Task<TOperationResult<TTimeWindow>> DeleteTimeWindowAsync(TTimeWindow timeWindow, string? token = null, CancellationToken ct = default);

        /// <summary>Редактирование окна времени.</summary>
        Task<TOperationResult<TTimeWindow>> EditTimeWindowAsync(TTimeWindow timeWindow, string? token = null, CancellationToken ct = default);

        /// <summary>Получение списка всех окон времени.</summary>
        Task<TOperationResult<TTimeWindow[]>> GetTimeWindowsAsync(string? token = null, CancellationToken ct = default);

        /// <summary>Добавление временного интервала в окно времени.</summary>
        Task<TOperationResult<TTimeInterval>> AddTimeIntervalAsync(TTimeWindow timeWindow, TTimeInterval timeInterval, string? token = null, CancellationToken ct = default);

        /// <summary>Удаление временного интервала.</summary>
        Task<TOperationResult<TTimeInterval>> DeleteTimeIntervalAsync(TTimeInterval timeInterval, string? token = null, CancellationToken ct = default);

        /// <summary>Редактирование временного интервала.</summary>
        Task<TOperationResult<TTimeInterval>> EditTimeIntervalAsync(TTimeInterval timeInterval, string? token = null, CancellationToken ct = default);

        /// <summary>Получение данных ключа по коду.</summary>
        Task<TOperationResult<TKeyData>> GetKeyDataAsync(string cardNo, string? token = null, CancellationToken ct = default);

        /// <summary>Получение данных ключа по ID.</summary>
        Task<TOperationResult<TKeyData>> GetKeyDataByIdAsync(int id, string? token = null, CancellationToken ct = default);

        /// <summary>Редактирование данных ключа.</summary>
        Task<TOperationResult<TKeyData>> UpdateKeyDataAsync(TKeyData keyData, string? token = null, CancellationToken ct = default);

        /// <summary>Добавление нового ключа.</summary>
        Task<TOperationResult<TKeyData>> AddKeyAsync(TKeyData keyData, string? token = null, CancellationToken ct = default);

        /// <summary>Удаление ключа.</summary>
        Task<TOperationResult<TKeyData>> DeleteKeyAsync(TKeyData keyData, string? token = null, CancellationToken ct = default);

        /// <summary>Получение списка ключей с фильтрацией и пагинацией.</summary>
        Task<TOperationResult<TKeyData[]>> GetKeysAsync(int? codeType = null, int? personId = null, TPersonData[]? persons = null, TAccessLevel[]? accessLevels = null, int offset = 0, int count = 0, string? token = null, CancellationToken ct = default);

        /// <summary>Количество ключей.</summary>
        Task<TOperationResult<int>> GetKeysCountAsync(int? codeType = null, int? personId = null, TPersonData[]? persons = null, TAccessLevel[]? accessLevels = null, string? token = null, CancellationToken ct = default);

        /// <summary>Асинхронный поток для постраничного получения всех уровней доступа.</summary>
        IAsyncEnumerable<TAccessLevel> GetAllAccessLevelsAsync(string? token = null, int pageSize = 100, CancellationToken ct = default);

        /// <summary>Асинхронный поток для постраничного получения всех ключей.</summary>
        IAsyncEnumerable<TKeyData> GetAllKeysAsync(int? codeType = null, int? personId = null, TPersonData[]? persons = null, TAccessLevel[]? accessLevels = null, string? token = null, int pageSize = 100, CancellationToken ct = default);
    }

    /// <summary>Методы для работы с устройствами, зонами и состояниями.</summary>
    public interface IDeviceService
    {
        /// <summary>Список компьютеров.</summary>
        Task<TOperationResult<TComputer[]>> GetComputersAsync(string? token = null, CancellationToken ct = default);

        /// <summary>Список COM-портов (устаревший).</summary>
        Task<TOperationResult<TComPort[]>> GetComPortsAsync(string? token = null, CancellationToken ct = default);

        /// <summary>Список устройств.</summary>
        Task<TOperationResult<TDevice[]>> GetDevicesAsync(string? token = null, CancellationToken ct = default);

        /// <summary>Устройство по ID.</summary>
        Task<TOperationResult<TDevice>> GetDeviceByIdAsync(int id, string? token = null, CancellationToken ct = default);

        /// <summary>Элементы устройства.</summary>
        Task<TOperationResult<TDeviceItem[]>> GetDeviceItemsAsync(int deviceId, string? token = null, CancellationToken ct = default);

        /// <summary>Количество элементов устройства.</summary>
        Task<TOperationResult<int>> GetDeviceItemsCountAsync(int deviceId, string? token = null, CancellationToken ct = default);

        /// <summary>Элемент устройства по ID.</summary>
        Task<TOperationResult<TDeviceItem>> GetDeviceItemByIdAsync(int id, string? token = null, CancellationToken ct = default);

        /// <summary>Список зон (разделов).</summary>
        Task<TOperationResult<TSection[]>> GetSectionsAsync(bool isIncludeItems = false, int offset = 0, int count = 0, string? token = null, CancellationToken ct = default);

        /// <summary>Количество зон.</summary>
        Task<TOperationResult<int>> GetSectionsCountAsync(string? token = null, CancellationToken ct = default);

        /// <summary>Зона по ID.</summary>
        Task<TOperationResult<TSection>> GetSectionByIdAsync(int id, bool isIncludeItems = false, string? token = null, CancellationToken ct = default);

        /// <summary>Список групп зон.</summary>
        Task<TOperationResult<TSectionsGroup[]>> GetSectionsGroupsAsync(bool isIncludeItems = false, int offset = 0, int count = 0, string? token = null, CancellationToken ct = default);

        /// <summary>Количество групп зон.</summary>
        Task<TOperationResult<int>> GetSectionsGroupsCountAsync(string? token = null, CancellationToken ct = default);

        /// <summary>Группа зон по ID.</summary>
        Task<TOperationResult<TSectionsGroup>> GetSectionsGroupByIdAsync(int id, bool isIncludeItems = false, string? token = null, CancellationToken ct = default);

        /// <summary>Элементы приборов, входящие в зону.</summary>
        Task<TOperationResult<TDeviceItem[]>> GetSectionItemsAsync(TSection section, int offset = 0, int count = 0, string? token = null, CancellationToken ct = default);

        /// <summary>Количество элементов в зоне.</summary>
        Task<TOperationResult<int>> GetSectionItemsCountAsync(TSection section, string? token = null, CancellationToken ct = default);

        /// <summary>Зоны, входящие в группу зон.</summary>
        Task<TOperationResult<TSection[]>> GetSectionsGroupItemsAsync(TSectionsGroup sectionsGroup, int offset = 0, int count = 0, string? token = null, CancellationToken ct = default);

        /// <summary>Количество зон в группе.</summary>
        Task<TOperationResult<int>> GetSectionsGroupItemsCountAsync(TSectionsGroup sectionsGroup, string? token = null, CancellationToken ct = default);

        /// <summary>Список связей считывателей с элементами.</summary>
        Task<TOperationResult<TReaderItem[]>> GetReaderItemsAsync(int readerId, int offset = 0, int count = 0, string? token = null, CancellationToken ct = default);

        /// <summary>Количество связей для считывателя.</summary>
        Task<TOperationResult<int>> GetReaderItemsCountAsync(int readerId, string? token = null, CancellationToken ct = default);

        /// <summary>Добавление связи считывателя с элементом.</summary>
        Task<TOperationResult<TReaderItem>> AddReaderItemAsync(TReaderItem readerItem, string? token = null, CancellationToken ct = default);

        /// <summary>Удаление связи считывателя с элементом.</summary>
        Task<TOperationResult<bool>> DeleteReaderItemAsync(TReaderItem readerItem, string? token = null, CancellationToken ct = default);

        /// <summary>Получение списка элементов системы с их состояниями.</summary>
        Task<TOperationResult<TItem[]>> GetItemsAsync(int offset = 0, int count = 0, string? token = null, CancellationToken ct = default);

        /// <summary>Получение элементов, изменившихся за период времени.</summary>
        Task<TOperationResult<TItem[]>> GetItemsByTimeOfChangeAsync(DateTime beginTime, DateTime endTime, string? token = null, CancellationToken ct = default);

        /// <summary>Количество элементов в системе.</summary>
        Task<TOperationResult<int>> GetItemsCountAsync(string? token = null, CancellationToken ct = default);

        /// <summary>Состояние элемента по ID и типу.</summary>
        Task<TOperationResult<TItem>> GetItemByIdAsync(int id, string itemType, string? token = null, CancellationToken ct = default);

        /// <summary>Список каналов распознавания.</summary>
        Task<TOperationResult<TRecognitionChannel[]>> GetRecognitionChannelsAsync(int offset = 0, int count = 0, string? token = null, CancellationToken ct = default);

        /// <summary>Количество каналов распознавания.</summary>
        Task<TOperationResult<int>> GetRecognitionChannelsCountAsync(string? token = null, CancellationToken ct = default);

        /// <summary>Канал распознавания по ID.</summary>
        Task<TOperationResult<TRecognitionChannel>> GetRecognitionChannelByIdAsync(int id, string? token = null, CancellationToken ct = default);
    }

    /// <summary>Методы управления визитами.</summary>
    public interface IVisitService
    {
        /// <summary>Список визитов.</summary>
        Task<TOperationResult<TVisitData[]>> GetVisitsAsync(string? token = null, CancellationToken ct = default);

        /// <summary>Визит по ID.</summary>
        Task<TOperationResult<TVisitData>> GetVisitByIdAsync(int id, string? token = null, CancellationToken ct = default);

        /// <summary>Визит по ID обезличенного сотрудника.</summary>
        Task<TOperationResult<TVisitData>> GetVisitByImpersonalPersonIdAsync(int impersonalPersonId, string? token = null, CancellationToken ct = default);

        /// <summary>Визит по ID сотрудника-посетителя.</summary>
        Task<TOperationResult<TVisitData>> GetVisitByPersonIdAsync(int personId, string? token = null, CancellationToken ct = default);

        /// <summary>Добавление визита.</summary>
        Task<TOperationResult<TVisitData>> AddVisitAsync(TVisitData visit, string? token = null, CancellationToken ct = default);

        /// <summary>Удаление визита.</summary>
        Task<TOperationResult<TVisitData>> DeleteVisitAsync(TVisitData visit, string? token = null, CancellationToken ct = default);

        /// <summary>Редактирование визита.</summary>
        Task<TOperationResult<TVisitData>> UpdateVisitAsync(TVisitData visit, string? token = null, CancellationToken ct = default);
    }

    /// <summary>Методы управления автомобилями.</summary>
    public interface IVehicleService
    {
        /// <summary>Список автомобилей.</summary>
        Task<TOperationResult<TCarData[]>> GetCarsAsync(string? token = null, CancellationToken ct = default);

        /// <summary>Автомобиль по ID.</summary>
        Task<TOperationResult<TCarData>> GetCarByIdAsync(int id, string? token = null, CancellationToken ct = default);

        /// <summary>Добавление автомобиля.</summary>
        Task<TOperationResult<TCarData>> AddCarAsync(TCarData car, string? token = null, CancellationToken ct = default);

        /// <summary>Удаление автомобиля.</summary>
        Task<TOperationResult<TCarData>> DeleteCarAsync(TCarData car, string? token = null, CancellationToken ct = default);

        /// <summary>Редактирование автомобиля.</summary>
        Task<TOperationResult<TCarData>> UpdateCarAsync(TCarData car, string? token = null, CancellationToken ct = default);

        /// <summary>Привязка автомобиля к сотруднику.</summary>
        Task<TOperationResult<TCarData>> AddPersonCarAsync(TCarData car, TPersonData person, string? token = null, CancellationToken ct = default);

        /// <summary>Отвязка автомобиля от сотрудника.</summary>
        Task<TOperationResult<TCarData>> DeletePersonCarAsync(TCarData car, TPersonData person, string? token = null, CancellationToken ct = default);

        /// <summary>Список автомобилей сотрудника.</summary>
        Task<TOperationResult<TCarData[]>> GetPersonCarsAsync(TPersonData person, string? token = null, CancellationToken ct = default);

        /// <summary>Список сотрудников, связанных с автомобилем.</summary>
        Task<TOperationResult<TPersonData[]>> GetCarPersonsAsync(TCarData car, string? token = null, CancellationToken ct = default);
    }

    /// <summary>Биометрические методы.</summary>
    public interface IBiometricService
    {
        /// <summary>Чтение отпечатка с биометрического считывателя.</summary>
        /// <param name="deviceId">Физический ID устройства.</param>
        /// <param name="printType">Тип: "FINGER", "FACE", "PALM".</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Данные отпечатка (строковый код).</returns>
        Task<TOperationResult<string>> GetBioPrintFromReaderAsync(int deviceId, string printType, string? token = null, CancellationToken ct = default);

        /// <summary>Отмена чтения отпечатка.</summary>
        Task<TOperationResult<bool>> CancelBioPrintReadingAsync(int deviceId, string printType, string? token = null, CancellationToken ct = default);

        /// <summary>Конвертация PIN-кода в формат Touch Memory.</summary>
        Task<TOperationResult<string>> ConvertPinToTouchMemoryAsync(string pin, CancellationToken ct = default);

        /// <summary>Конвертация фото в биометрический шаблон.</summary>
        Task<TOperationResult<string>> ConvertImageToBioTemplateAsync(byte[] image, CancellationToken ct = default);

        /// <summary>Извлечение PIN-кода из Touch Memory.</summary>
        Task<TOperationResult<string>> GetPinFromTouchMemoryAsync(string code, CancellationToken ct = default);
    }

    /// <summary>Методы управления организациями, подразделениями, должностями и т.д.</summary>
    public interface IOrganizationService
    {
        /// <summary>Список организаций.</summary>
        Task<TOperationResult<TCompany[]>> GetCompaniesAsync(bool isEmployees = false, bool isVisitors = false, string? token = null, CancellationToken ct = default);

        /// <summary>Поиск организаций по названию.</summary>
        Task<TOperationResult<TCompany[]>> SearchCompanyAsync(string name, string? token = null, CancellationToken ct = default);

        /// <summary>Организация по ID.</summary>
        Task<TOperationResult<TCompany>> GetCompanyByIdAsync(int id, string? token = null, CancellationToken ct = default);

        /// <summary>Создание организации.</summary>
        Task<TOperationResult<TCompany>> CreateCompanyAsync(TCompany company, string? token = null, CancellationToken ct = default);

        /// <summary>Редактирование организации.</summary>
        Task<TOperationResult<TCompany>> UpdateCompanyAsync(TCompany company, string? token = null, CancellationToken ct = default);

        /// <summary>Удаление организации.</summary>
        Task<TOperationResult<TCompany>> DeleteCompanyAsync(TCompany company, string? token = null, CancellationToken ct = default);

        /// <summary>Список подразделений.</summary>
        Task<TOperationResult<TDepartment[]>> GetDepartmentsAsync(string? token = null, CancellationToken ct = default);

        /// <summary>Поиск подразделений по названию.</summary>
        Task<TOperationResult<TDepartment[]>> SearchDepartmentAsync(string name, string? token = null, CancellationToken ct = default);

        /// <summary>Подразделение по ID.</summary>
        Task<TOperationResult<TDepartment>> GetDepartmentByIdAsync(int id, string? token = null, CancellationToken ct = default);

        /// <summary>Создание подразделения.</summary>
        Task<TOperationResult<TDepartment>> CreateDepartmentAsync(TDepartment department, string? token = null, CancellationToken ct = default);

        /// <summary>Редактирование подразделения.</summary>
        Task<TOperationResult<TDepartment>> UpdateDepartmentAsync(TDepartment department, string? token = null, CancellationToken ct = default);

        /// <summary>Удаление подразделения.</summary>
        Task<TOperationResult<TDepartment>> DeleteDepartmentAsync(TDepartment department, string? token = null, CancellationToken ct = default);

        /// <summary>Список должностей.</summary>
        Task<TOperationResult<TPosition[]>> GetPositionsAsync(string? token = null, CancellationToken ct = default);

        /// <summary>Поиск должностей по названию.</summary>
        Task<TOperationResult<TPosition[]>> SearchPositionAsync(string name, string? token = null, CancellationToken ct = default);

        /// <summary>Должность по ID.</summary>
        Task<TOperationResult<TPosition>> GetPositionByIdAsync(int id, string? token = null, CancellationToken ct = default);

        /// <summary>Создание должности.</summary>
        Task<TOperationResult<TPosition>> CreatePositionAsync(TPosition position, string? token = null, CancellationToken ct = default);

        /// <summary>Редактирование должности.</summary>
        Task<TOperationResult<TPosition>> UpdatePositionAsync(TPosition position, string? token = null, CancellationToken ct = default);

        /// <summary>Удаление должности.</summary>
        Task<TOperationResult<TPosition>> DeletePositionAsync(TPosition position, string? token = null, CancellationToken ct = default);

        /// <summary>Список групп эвакуации.</summary>
        Task<TOperationResult<TExitGroup[]>> GetExitGroupsAsync(string? token = null, CancellationToken ct = default);

        /// <summary>Поиск групп эвакуации по названию.</summary>
        Task<TOperationResult<TExitGroup[]>> SearchExitGroupAsync(string name, string? token = null, CancellationToken ct = default);

        /// <summary>Группа эвакуации по ID.</summary>
        Task<TOperationResult<TExitGroup>> GetExitGroupByIdAsync(int id, string? token = null, CancellationToken ct = default);

        /// <summary>Создание группы эвакуации.</summary>
        Task<TOperationResult<TExitGroup>> CreateExitGroupAsync(TExitGroup exitGroup, string? token = null, CancellationToken ct = default);

        /// <summary>Редактирование группы эвакуации.</summary>
        Task<TOperationResult<TExitGroup>> UpdateExitGroupAsync(TExitGroup exitGroup, string? token = null, CancellationToken ct = default);

        /// <summary>Удаление группы эвакуации.</summary>
        Task<TOperationResult<TExitGroup>> DeleteExitGroupAsync(TExitGroup exitGroup, string? token = null, CancellationToken ct = default);

        /// <summary>Список комнат.</summary>
        Task<TOperationResult<TRoom[]>> GetRoomsAsync(string? token = null, CancellationToken ct = default);

        /// <summary>Поиск комнат по названию.</summary>
        Task<TOperationResult<TRoom[]>> SearchRoomAsync(string name, string? token = null, CancellationToken ct = default);

        /// <summary>Комната по ID.</summary>
        Task<TOperationResult<TRoom>> GetRoomByIdAsync(int id, string? token = null, CancellationToken ct = default);

        /// <summary>Создание комнаты.</summary>
        Task<TOperationResult<TRoom>> CreateRoomAsync(TRoom room, string? token = null, CancellationToken ct = default);

        /// <summary>Редактирование комнаты.</summary>
        Task<TOperationResult<TRoom>> UpdateRoomAsync(TRoom room, string? token = null, CancellationToken ct = default);

        /// <summary>Удаление комнаты.</summary>
        Task<TOperationResult<TRoom>> DeleteRoomAsync(TRoom room, string? token = null, CancellationToken ct = default);
    }

    /// <summary>Методы для получения журнала изменений БД.</summary>
    public interface IChangeLogService
    {
        /// <summary>Изменения в уровнях доступа.</summary>
        Task<TOperationResult<TDbChangeLogItem[]>> GetChangedAccessLevelsAsync(DateTime beginTime, DateTime endTime, string? token = null, CancellationToken ct = default);

        /// <summary>Изменения в элементах уровней доступа.</summary>
        Task<TOperationResult<TDbChangeLogItem[]>> GetChangedAccessLevelItemsAsync(DateTime beginTime, DateTime endTime, string? token = null, CancellationToken ct = default);

        /// <summary>Изменения в окнах времени.</summary>
        Task<TOperationResult<TDbChangeLogItem[]>> GetChangedTimeWindowsAsync(DateTime beginTime, DateTime endTime, string? token = null, CancellationToken ct = default);

        /// <summary>Изменения во временных интервалах.</summary>
        Task<TOperationResult<TDbChangeLogItem[]>> GetChangedTimeIntervalsAsync(DateTime beginTime, DateTime endTime, string? token = null, CancellationToken ct = default);
    }

    /// <summary>Методы авторизации и получения токенов.</summary>
    public interface IAuthService
    {
        /// <summary>Получение токена по логину и MD5-паролю.</summary>
        /// <param name="login">Логин пользователя (тип "Удалённое управление").</param>
        /// <param name="md5Passw">MD5-хеш пароля.</param>
        /// <returns>Токен авторизации.</returns>
        Task<TOperationResult<string>> GetLoginTokenAsync(string login, string md5Passw, CancellationToken ct = default);

        /// <summary>Продление времени действия токена (на 300 секунд).</summary>
        /// <param name="token">Токен для продления.</param>
        /// <returns>Продлённый токен.</returns>
        Task<TOperationResult<string>> ExtendTokenExpirationAsync(string token, CancellationToken ct = default);

        /// <summary>Получение списка элементов, доступных пользователю с указанным логином.</summary>
        /// <param name="token">Токен авторизованного пользователя.</param>
        /// <param name="login">Логин пользователя, для которого запрашивается информация.</param>
        /// <param name="items">Фильтр по элементам (если пусто – все доступные).</param>
        /// <returns>Список элементов с правами.</returns>
        Task<TOperationResult<TItem[]>> GetItemsForLoginAsync(string token, string login, TItem[]? items = null, CancellationToken ct = default);
    }

    /// <summary>Методы управления элементами и получения АЦП.</summary>
    public interface IControlService
    {
        /// <summary>Управление элементами системы (взять/снять зону, открыть дверь и т.д.).</summary>
        /// <param name="token">Токен авторизации.</param>
        /// <param name="items">Список элементов для управления.</param>
        /// <param name="command">Код команды.</param>
        /// <param name="action">Дополнительные данные.</param>
        /// <param name="personId">Идентификатор хозоргана.</param>
        /// <param name="passwordId">Идентификатор пароля.</param>
        /// <returns>Обновлённые состояния элементов.</returns>
        Task<TOperationResult<TItem[]>> ControlItemsAsync(string token, TItem[] items, int command, int action = 0, int? personId = null, int? passwordId = null, CancellationToken ct = default);

        /// <summary>Запрос значений АЦП для входов и выходов за период.</summary>
        /// <param name="beginTime">Начало периода.</param>
        /// <param name="endTime">Конец периода.</param>
        /// <param name="items">Список элементов (входов/выходов).</param>
        /// <param name="token">Токен авторизации.</param>
        /// <returns>Список значений АЦП.</returns>
        Task<TOperationResult<TItemADCValue[]>> GetADCValuesAsync(DateTime beginTime, DateTime endTime, TItem[] items, string? token = null, CancellationToken ct = default);

        /// <summary>Получение списка сценариев управления.</summary>
        Task<TOperationResult<TScript[]>> GetScriptsAsync(string? token = null, CancellationToken ct = default);

        /// <summary>Получение списка типов уважительных причин отсутствия.</summary>
        Task<TOperationResult<TAbsenceReasonType[]>> GetAbsenceReasonTypesAsync(string? token = null, CancellationToken ct = default);

        /// <summary>Тип уважительной причины по ID.</summary>
        Task<TOperationResult<TAbsenceReasonType>> GetAbsenceReasonTypeByIdAsync(int id, string? token = null, CancellationToken ct = default);

        /// <summary>Добавление типа уважительной причины.</summary>
        Task<TOperationResult<TAbsenceReasonType>> AddAbsenceReasonTypeAsync(TAbsenceReasonType absenceReasonType, string? token = null, CancellationToken ct = default);

        /// <summary>Удаление типа уважительной причины.</summary>
        Task<TOperationResult<TAbsenceReasonType>> DeleteAbsenceReasonTypeAsync(TAbsenceReasonType absenceReasonType, string? token = null, CancellationToken ct = default);
    }

    /// <summary>Общий интерфейс клиента, объединяющий все функциональные группы и дополнительные методы.</summary>
    public interface IOrionProClient :
        ISystemService,
        IEventService,
        IPersonService,
        IAccessControlService,
        IDeviceService,
        IVisitService,
        IVehicleService,
        IBiometricService,
        IOrganizationService,
        IChangeLogService,
        IAuthService,
        IControlService,
        IDisposable
    {
        /// <summary>Событие, возникающее при изменении прогресса предзагрузки данных.</summary>
        event EventHandler<CacheProgressEventArgs>? ProgressChanged;

        /// <summary>Очистка всего кэша и предзагруженных данных.</summary>
        void ClearCache();

        /// <summary>Удаление конкретного элемента из кэша.</summary>
        /// <param name="key">Ключ кэша.</param>
        void RemoveCacheItem(string key);

        /// <summary>Предзагрузка всех справочных данных в кэш.</summary>
        /// <param name="token">Токен авторизации.</param>
        /// <param name="progress">Прогресс (0-100).</param>
        /// <param name="ct">Токен отмены.</param>
        Task PreloadAllDataAsync(string? token = null, IProgress<int>? progress = null, CancellationToken ct = default);

        /// <summary>Сохранить текущий кэш в файл.</summary>
        /// <param name="filePath">Путь к файлу (если null, используется из настроек).</param>
        /// <param name="ct">Токен отмены.</param>
        Task SaveCacheToFileAsync(string? filePath = null, CancellationToken ct = default);

        /// <summary>Загрузить кэш из файла.</summary>
        /// <param name="filePath">Путь к файлу.</param>
        /// <param name="ct">Токен отмены.</param>
        Task LoadCacheFromFileAsync(string? filePath = null, CancellationToken ct = default);

        /// <summary>Получить предзагруженные данные по ключу.</summary>
        /// <typeparam name="T">Тип данных.</typeparam>
        /// <param name="key">Ключ коллекции.</param>
        /// <returns>Данные или null.</returns>
        T? GetPreloadedData<T>(string key);

        /// <summary>Получить список ключей предзагруженных коллекций.</summary>
        IEnumerable<string> GetPreloadedKeys();

        /// <summary>Проверить, предзагружена ли коллекция с указанным ключом.</summary>
        bool IsPreloaded(string key);

        /// <summary>Признак завершения предзагрузки всех данных.</summary>
        bool IsPreloadCompleted { get; }

        /// <summary>Корректное завершение работы клиента (сохранение кэша, освобождение ресурсов).</summary>
        Task ShutdownAsync(CancellationToken ct = default);
    }

    // =====================================================================
    //  7. РЕАЛИЗАЦИЯ КЛИЕНТА (основная часть)
    // =====================================================================

    /// <summary>Клиент для взаимодействия с модулем интеграции Orion Pro через JSON-RPC.</summary>
    public partial class OrionProClient : IOrionProClient
    {
        private readonly HttpClient _httpClient;
        private readonly OrionProClientOptions _options;
        private readonly SimpleMemoryCache _cache;
        private readonly IOrionProLogger _logger;
        private readonly JsonSerializerOptions _jsonOptions;
        private readonly string _jsonRpcUrl;

        private string? _authToken;
        private DateTime _tokenExpiration = DateTime.MinValue;
        private readonly SemaphoreSlim _tokenLock = new SemaphoreSlim(1, 1);

        private readonly Dictionary<string, object> _preloadedData = new Dictionary<string, object>();
        private bool _isPreloadCompleted = false;

        /// <inheritdoc />
        public bool IsPreloadCompleted => _isPreloadCompleted;

        /// <inheritdoc />
        public event EventHandler<CacheProgressEventArgs>? ProgressChanged;

        /// <summary>Инициализирует новый экземпляр клиента с указанными настройками.</summary>
        /// <param name="options">Настройки клиента.</param>
        /// <param name="logger">Реализация логгера (опционально).</param>
        /// <exception cref="ArgumentNullException">Если options равен null.</exception>
        /// <exception cref="ArgumentException">Если BaseUrl пуст.</exception>
        public OrionProClient(OrionProClientOptions options, IOrionProLogger? logger = null)
        {
            _options = options ?? throw new ArgumentNullException(nameof(options));
            if (string.IsNullOrWhiteSpace(_options.BaseUrl))
                throw new ArgumentException("BaseUrl не может быть пустым", nameof(options));

            _httpClient = new HttpClient { Timeout = _options.Timeout };
            _cache = new SimpleMemoryCache();
            _logger = logger ?? new NullOrionProLogger();

            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
            };

            var baseUrl = _options.BaseUrl.TrimEnd('/');
            var path = _options.JsonRpcPath.TrimStart('/');
            _jsonRpcUrl = $"{baseUrl}/{path}";

            if (!_options.IsDemoMode && !string.IsNullOrEmpty(_options.DefaultLogin) && !string.IsNullOrEmpty(_options.DefaultMd5Password))
                _ = Task.Run(async () => await AutoLoginAsync());

            if (_options.IsDemoMode && _options.LoadCacheFromFileOnStart)
                _ = Task.Run(async () => await LoadCacheFromFileAsync(_options.CacheFilePath));

            if (!_options.IsDemoMode && _options.PreloadCacheOnStart)
                _ = Task.Run(async () =>
                {
                    try
                    {
                        string? token = null;
                        if (!string.IsNullOrEmpty(_options.DefaultLogin) && !string.IsNullOrEmpty(_options.DefaultMd5Password))
                        {
                            var loginResult = await GetLoginTokenAsync(_options.DefaultLogin, _options.DefaultMd5Password);
                            if (loginResult.Success)
                                token = loginResult.OperationResult;
                        }
                        await PreloadAllDataAsync(token);
                    }
                    catch (Exception ex) { _logger.LogError(ex, "Ошибка при фоновой предзагрузке данных."); }
                });
        }

        private async Task AutoLoginAsync()
        {
            try
            {
                var result = await GetLoginTokenAsync(_options.DefaultLogin!, _options.DefaultMd5Password!);
                if (result.Success)
                {
                    _authToken = result.OperationResult;
                    _tokenExpiration = DateTime.UtcNow.AddSeconds(300);
                    _logger.LogInformation("Автоматическая авторизация успешна, токен: " + _authToken);
                }
                else _logger.LogWarning("Автоматическая авторизация не удалась: " + result.ServiceError?.Description);
            }
            catch (Exception ex) { _logger.LogError(ex, "Ошибка при автоматической авторизации"); }
        }

        /// <inheritdoc />
        public void Dispose()
        {
            _httpClient?.Dispose();
            _cache?.Dispose();
            _tokenLock?.Dispose();
        }

        /// <inheritdoc />
        public void ClearCache()
        {
            _cache.Clear();
            _preloadedData.Clear();
            _isPreloadCompleted = false;
            _logger.LogDebug("Кэш и предзагруженные данные очищены.");
        }

        /// <inheritdoc />
        public void RemoveCacheItem(string key)
        {
            _cache.Remove(key);
            _logger.LogDebug("Удалён элемент кэша: " + key);
        }

        /// <inheritdoc />
        public T? GetPreloadedData<T>(string key)
        {
            if (_preloadedData.TryGetValue(key, out var value) && value is T typed)
                return typed;
            return default;
        }

        /// <inheritdoc />
        public IEnumerable<string> GetPreloadedKeys() => _preloadedData.Keys;

        /// <inheritdoc />
        public bool IsPreloaded(string key) => _preloadedData.ContainsKey(key);

        /// <inheritdoc />
        public async Task PreloadAllDataAsync(string? token = null, IProgress<int>? progress = null, CancellationToken ct = default)
        {
            if (_options.IsDemoMode)
            {
                _logger.LogInformation("Демо-режим: предзагрузка не требуется.");
                _isPreloadCompleted = true;
                OnProgressChanged(new CacheProgressEventArgs { StatusMessage = "Готово (демо-режим)", CompletedCount = 1, TotalCount = 1 });
                progress?.Report(100);
                return;
            }

            _logger.LogInformation("Начало асинхронной предзагрузки всех данных в кэш...");

            var tasks = new List<(string key, Func<Task> loader)>
            {
                ("persons", async () => await LoadAndCacheAsync("persons", async () => await GetPersonsAsync(withoutPhoto: true, count: 0, token: token, ct: ct))),
                ("accessLevels", async () => await LoadAndCacheAsync("accessLevels", async () => await GetAccessLevelsAsync(offset: 0, count: 0, token: token, ct: ct))),
                ("entryPoints", async () => await LoadAndCacheAsync("entryPoints", async () => await GetEntryPointsAsync(offset: 0, count: 0, token: token, ct: ct))),
                ("accessZones", async () => await LoadAndCacheAsync("accessZones", async () => await GetAccessZonesAsync(token: token, ct: ct))),
                ("devices", async () => await LoadAndCacheAsync("devices", async () => await GetDevicesAsync(token: token, ct: ct))),
                ("sections", async () => await LoadAndCacheAsync("sections", async () => await GetSectionsAsync(isIncludeItems: false, token: token, ct: ct))),
                ("sectionsGroups", async () => await LoadAndCacheAsync("sectionsGroups", async () => await GetSectionsGroupsAsync(isIncludeItems: false, token: token, ct: ct))),
                ("computers", async () => await LoadAndCacheAsync("computers", async () => await GetComputersAsync(token: token, ct: ct))),
                ("timeWindows", async () => await LoadAndCacheAsync("timeWindows", async () => await GetTimeWindowsAsync(token: token, ct: ct))),
                ("keys", async () => await LoadAndCacheAsync("keys", async () => await GetKeysAsync(offset: 0, count: 0, token: token, ct: ct))),
                ("companies", async () => await LoadAndCacheAsync("companies", async () => await GetCompaniesAsync(token: token, ct: ct))),
                ("departments", async () => await LoadAndCacheAsync("departments", async () => await GetDepartmentsAsync(token: token, ct: ct))),
                ("positions", async () => await LoadAndCacheAsync("positions", async () => await GetPositionsAsync(token: token, ct: ct))),
                ("exitGroups", async () => await LoadAndCacheAsync("exitGroups", async () => await GetExitGroupsAsync(token: token, ct: ct))),
                ("rooms", async () => await LoadAndCacheAsync("rooms", async () => await GetRoomsAsync(token: token, ct: ct))),
                ("scripts", async () => await LoadAndCacheAsync("scripts", async () => await GetScriptsAsync(token: token, ct: ct))),
                ("recognitionChannels", async () => await LoadAndCacheAsync("recognitionChannels", async () => await GetRecognitionChannelsAsync(offset: 0, count: 0, token: token, ct: ct))),
                ("absenceReasonTypes", async () => await LoadAndCacheAsync("absenceReasonTypes", async () => await GetAbsenceReasonTypesAsync(token: token, ct: ct))),
            };

            int total = tasks.Count;
            int completed = 0;

            var runningTasks = tasks.Select(async t =>
            {
                try { await t.loader(); }
                catch (Exception ex) { _logger.LogError(ex, "Ошибка при загрузке коллекции " + t.key); }
                finally
                {
                    int currentCompleted = Interlocked.Increment(ref completed);
                    int percent = total > 0 ? (currentCompleted * 100) / total : 100;
                    var args = new CacheProgressEventArgs
                    {
                        CurrentCollection = t.key,
                        CompletedCount = currentCompleted,
                        TotalCount = total,
                        StatusMessage = $"Загрузка {t.key} завершена ({currentCompleted}/{total})"
                    };
                    OnProgressChanged(args);
                    progress?.Report(percent);
                    _logger.LogInformation($"Прогресс предзагрузки: {percent}% ({currentCompleted}/{total})");
                }
            }).ToArray();

            await Task.WhenAll(runningTasks);

            _isPreloadCompleted = true;
            OnProgressChanged(new CacheProgressEventArgs { CompletedCount = total, TotalCount = total, StatusMessage = "Предзагрузка завершена" });
            progress?.Report(100);
            _logger.LogInformation("Предзагрузка данных завершена.");
        }

        /// <summary>Вызывает событие прогресса.</summary>
        protected virtual void OnProgressChanged(CacheProgressEventArgs e) => ProgressChanged?.Invoke(this, e);

        private async Task LoadAndCacheAsync<T>(string key, Func<Task<TOperationResult<T>>> loader)
        {
            try
            {
                var result = await loader();
                if (result.Success && result.OperationResult != null)
                {
                    _preloadedData[key] = result.OperationResult;
                    _logger.LogDebug($"Загружена коллекция {key} (тип {typeof(T).Name})");
                }
                else _logger.LogWarning($"Не удалось загрузить коллекцию {key}: {result.ServiceError?.Description}");
            }
            catch (Exception ex) { _logger.LogError(ex, $"Ошибка при загрузке коллекции {key}"); }
        }

        /// <inheritdoc />
        public async Task SaveCacheToFileAsync(string? filePath = null, CancellationToken ct = default)
        {
            filePath ??= _options.CacheFilePath;
            _logger.LogInformation($"Сохранение кэша в файл: {filePath}");
            try
            {
                var cacheSnapshot = new Dictionary<string, object>();
                foreach (var kv in _preloadedData) cacheSnapshot[kv.Key] = kv.Value;
                var json = JsonSerializer.Serialize(cacheSnapshot, _jsonOptions);
                await File.WriteAllTextAsync(filePath, json, ct);
                _logger.LogInformation("Кэш сохранён успешно.");
            }
            catch (Exception ex) { _logger.LogError(ex, "Ошибка при сохранении кэша в файл."); throw; }
        }

        /// <inheritdoc />
        public async Task LoadCacheFromFileAsync(string? filePath = null, CancellationToken ct = default)
        {
            filePath ??= _options.CacheFilePath;
            if (!File.Exists(filePath)) { _logger.LogWarning($"Файл кэша не найден: {filePath}"); return; }
            _logger.LogInformation($"Загрузка кэша из файла: {filePath}");
            try
            {
                var json = await File.ReadAllTextAsync(filePath, ct);
                var data = JsonSerializer.Deserialize<Dictionary<string, object>>(json, _jsonOptions);
                if (data != null)
                {
                    foreach (var kv in data) _preloadedData[kv.Key] = kv.Value;
                    _logger.LogInformation($"Загружено {data.Count} коллекций из кэша.");
                }
            }
            catch (Exception ex) { _logger.LogError(ex, "Ошибка при загрузке кэша из файла."); throw; }
        }

        /// <inheritdoc />
        public async Task ShutdownAsync(CancellationToken ct = default)
        {
            if (_options.SaveCacheOnDispose && !_options.IsDemoMode && _isPreloadCompleted)
                await SaveCacheToFileAsync(null, ct);
            ClearCache();
            _httpClient?.Dispose();
            _cache?.Dispose();
            _tokenLock?.Dispose();
        }

        private async Task<TOperationResult<T>> CallMethodAsync<T>(
            string method,
            object? parameters,
            string? token = null,
            CancellationToken ct = default,
            bool useCache = false,
            string? cacheKey = null)
        {
            if (_options.IsDemoMode)
                return GenerateDemoResult<T>(method, parameters);

            if (useCache && !string.IsNullOrEmpty(cacheKey))
            {
                if (_cache.TryGet<TOperationResult<T>>(cacheKey, out var cached))
                    return cached;
            }

            int attempts = 0;
            int delay = _options.RetryDelayMilliseconds;
            while (true)
            {
                try
                {
                    var result = await SendRequestAsync<T>(method, parameters, token, ct);
                    if (result.Success && useCache && !string.IsNullOrEmpty(cacheKey) && _options.CacheDurationSeconds > 0)
                        _cache.Set(cacheKey, result, TimeSpan.FromSeconds(_options.CacheDurationSeconds));
                    return result;
                }
                catch (Exception ex) when (attempts < _options.MaxRetryAttempts && !ct.IsCancellationRequested)
                {
                    _logger.LogWarning($"Ошибка при вызове {method}, попытка {attempts + 1}/{_options.MaxRetryAttempts}: {ex.Message}");
                    await Task.Delay(delay, ct);
                    delay *= 2;
                    attempts++;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Критическая ошибка при вызове {method}");
                    return new TOperationResult<T>
                    {
                        Success = false,
                        ServiceError = new TServiceError
                        {
                            ErrorCode = "EXCEPTION",
                            Description = ex.Message,
                            InnerExceptionMessage = ex.InnerException?.Message ?? string.Empty
                        }
                    };
                }
            }
        }

        private async Task<TOperationResult<T>> SendRequestAsync<T>(
            string method,
            object? parameters,
            string? token = null,
            CancellationToken ct = default)
        {
            string? effectiveToken = token ?? _authToken;

            if (_options.AutoRefreshToken && !string.IsNullOrEmpty(effectiveToken) && DateTime.UtcNow >= _tokenExpiration)
            {
                await _tokenLock.WaitAsync(ct);
                try
                {
                    if (DateTime.UtcNow >= _tokenExpiration && !string.IsNullOrEmpty(_authToken))
                    {
                        var extendResult = await ExtendTokenExpirationAsync(_authToken, ct);
                        if (extendResult.Success)
                        {
                            effectiveToken = _authToken = extendResult.OperationResult;
                            _tokenExpiration = DateTime.UtcNow.AddSeconds(300);
                            _logger.LogDebug("Токен продлён");
                        }
                        else
                        {
                            _authToken = null;
                            _tokenExpiration = DateTime.MinValue;
                            _logger.LogWarning("Не удалось продлить токен, попытка автологина");
                            if (!string.IsNullOrEmpty(_options.DefaultLogin) && !string.IsNullOrEmpty(_options.DefaultMd5Password))
                                await AutoLoginAsync();
                            effectiveToken = _authToken;
                        }
                    }
                }
                finally { _tokenLock.Release(); }
            }

            object finalParams = parameters ?? new { };
            if (!string.IsNullOrEmpty(effectiveToken))
            {
                var paramJson = JsonSerializer.Serialize(parameters ?? new { }, _jsonOptions);
                var dict = JsonSerializer.Deserialize<Dictionary<string, object>>(paramJson, _jsonOptions);
                if (dict == null) dict = new Dictionary<string, object>();
                if (!dict.ContainsKey("token"))
                    dict["token"] = effectiveToken;
                finalParams = dict;
            }

            var request = new
            {
                jsonrpc = "2.0",
                method = method,
                @params = finalParams,
                id = Guid.NewGuid().ToString("N")
            };

            string jsonRequest = JsonSerializer.Serialize(request, _jsonOptions);
            var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

            using var response = await _httpClient.PostAsync(_jsonRpcUrl, content, ct);
            response.EnsureSuccessStatusCode();

            string jsonResponse = await response.Content.ReadAsStringAsync(ct);
            using var doc = JsonDocument.Parse(jsonResponse);
            var root = doc.RootElement;

            if (root.TryGetProperty("error", out var errorElement))
            {
                var code = errorElement.TryGetProperty("code", out var codeProp) ? codeProp.GetInt32().ToString() : "UNKNOWN";
                var message = errorElement.TryGetProperty("message", out var msgProp) ? msgProp.GetString() : "Unknown error";
                var data = errorElement.TryGetProperty("data", out var dataProp) ? dataProp.ToString() : null;
                return new TOperationResult<T>
                {
                    Success = false,
                    ServiceError = new TServiceError
                    {
                        ErrorCode = code,
                        Description = message ?? string.Empty,
                        InnerExceptionMessage = data ?? string.Empty
                    }
                };
            }

            if (root.TryGetProperty("result", out var resultElement))
            {
                if (resultElement.ValueKind == JsonValueKind.Object && resultElement.TryGetProperty("success", out var _))
                {
                    var opResult = JsonSerializer.Deserialize<TOperationResult<T>>(resultElement.GetRawText(), _jsonOptions);
                    return opResult!;
                }
                else
                {
                    var value = JsonSerializer.Deserialize<T>(resultElement.GetRawText(), _jsonOptions);
                    return new TOperationResult<T> { Success = true, OperationResult = value };
                }
            }

            return new TOperationResult<T>
            {
                Success = false,
                ServiceError = new TServiceError { ErrorCode = "UNKNOWN", Description = "Неизвестный формат ответа" }
            };
        }

        private TOperationResult<T> GenerateDemoResult<T>(string method, object? parameters)
        {
            var methodToKey = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["getPersons"] = "persons",
                ["getAccessLevels"] = "accessLevels",
                ["getEntryPoints"] = "entryPoints",
                ["getAccessZones"] = "accessZones",
                ["getDevices"] = "devices",
                ["getSections"] = "sections",
                ["getSectionsGroups"] = "sectionsGroups",
                ["getComputers"] = "computers",
                ["getTimeWindows"] = "timeWindows",
                ["getKeys"] = "keys",
                ["getCompanies"] = "companies",
                ["getDepartments"] = "departments",
                ["getPositions"] = "positions",
                ["getExitGroups"] = "exitGroups",
                ["getRooms"] = "rooms",
                ["getScripts"] = "scripts",
                ["getRecognitionChannels"] = "recognitionChannels",
                ["getAbsenceReasonTypes"] = "absenceReasonTypes",
                ["getCars"] = "cars",
                ["getVisits"] = "visits",
                ["getKeyData"] = "keys",
                ["getKeyDataById"] = "keys",
            };

            if (methodToKey.TryGetValue(method, out var key) && _preloadedData.TryGetValue(key, out var data) && data is T typedData)
            {
                _logger.LogDebug($"Демо-режим: возвращены реальные данные для {method} (ключ {key})");
                return new TOperationResult<T> { Success = true, OperationResult = typedData };
            }

            T? result = default;
            if (typeof(T).IsArray)
                result = (T)Activator.CreateInstance(typeof(T), new object[] { 0 });
            else if (typeof(T) == typeof(bool)) result = (T)(object)true;
            else if (typeof(T) == typeof(int)) result = (T)(object)0;
            else if (typeof(T) == typeof(string)) result = (T)(object)"demo";
            else if (typeof(T).IsClass && typeof(T) != typeof(string))
                try { result = Activator.CreateInstance<T>(); } catch { }

            _logger.LogDebug($"Демо-режим: возвращена заглушка для {method}");
            return new TOperationResult<T> { Success = true, OperationResult = result };
        }
    }

    // =====================================================================
    //  8. РЕАЛИЗАЦИЯ ВСЕХ МЕТОДОВ ИНТЕРФЕЙСОВ
    // =====================================================================

    // ----- ISystemService -----
    public partial class OrionProClient : ISystemService
    {
        /// <inheritdoc />
        public Task<TOperationResult<bool>> GetReplServiceAsync(CancellationToken ct = default)
            => CallMethodAsync<bool>("getReplService", null, null, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TServiceInfo>> GetServiceInfoAsync(CancellationToken ct = default)
            => CallMethodAsync<TServiceInfo>("getServiceInfo", null, null, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TItemTypeInfo[]>> GetAdditionalTypesForItemTypeAsync(string itemType, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TItemTypeInfo[]>("getAdditionalTypesForItemType", new { itemType }, token, ct, true, $"AdditionalTypes_{itemType}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TEventType[]>> GetEventTypesAsync(string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TEventType[]>("getEventTypes", null, token, ct, true, $"EventTypes_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TEventType[]>> GetEventTypesForItemTypeAsync(string itemType, int additionalType, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TEventType[]>("getEventTypesForItemType", new { itemType, additionalType }, token, ct, true, $"EventTypesForItem_{itemType}_{additionalType}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TEventsGroup[]>> GetEventsGroupsAsync(string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TEventsGroup[]>("getEventsGroups", null, token, ct, true, $"EventsGroups_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TEventsGroup>> GetEventsGroupByIdAsync(int id, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TEventsGroup>("getEventsGroupById", new { id }, token, ct, true, $"EventsGroup_{id}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TEventsGroup[]>> GetEventsGroupsByEventTypeIdAsync(int eventTypeId, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TEventsGroup[]>("getEventsGroupsByEventTypeId", new { eventTypeId }, token, ct, true, $"EventsGroupsByEventType_{eventTypeId}_{token}");
    }

    // ----- IEventService -----
    public partial class OrionProClient : IEventService
    {
        /// <inheritdoc />
        public Task<TOperationResult<TEvent[]>> GetEventsAsync(DateTime? beginTime = null, DateTime? endTime = null, int[]? eventTypes = null, int offset = 0, int count = 0, TPersonData[]? persons = null, TEntryPoint[]? entryPoints = null, TSection[]? sections = null, TSectionsGroup[]? sectionsGroups = null, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TEvent[]>("getEvents", new { beginTime, endTime, eventTypes, offset, count, persons, entryPoints, sections, sectionsGroups }, token, ct, false);

        /// <inheritdoc />
        public Task<TOperationResult<int>> GetEventsCountAsync(DateTime? beginTime = null, DateTime? endTime = null, int[]? eventTypes = null, TPersonData[]? persons = null, TEntryPoint[]? entryPoints = null, TSection[]? sections = null, TSectionsGroup[]? sectionsGroups = null, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<int>("getEventsCount", new { beginTime, endTime, eventTypes, persons, entryPoints, sections, sectionsGroups }, token, ct, false);

        /// <inheritdoc />
        public Task<TOperationResult<TEvent[]>> GetEventsFromIdAsync(int id, int[]? eventTypes = null, TPersonData[]? persons = null, TEntryPoint[]? entryPoints = null, TSection[]? sections = null, TSectionsGroup[]? sectionsGroups = null, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TEvent[]>("getEventsFromId", new { id, eventTypes, persons, entryPoints, sections, sectionsGroups }, token, ct, false);

        /// <inheritdoc />
        public Task<TOperationResult<string>> SubscribeEventsAsync(string callbackUrl, string jsonRpcMethodName, TEventType[]? eventTypes = null, TPersonData[]? persons = null, TEntryPoint[]? entryPoints = null, TSection[]? sections = null, TSectionsGroup[]? sectionsGroups = null, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<string>("subscribeEvents", new { callbackUrl, jsonRpcMethodName, eventTypes, persons, entryPoints, sections, sectionsGroups }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<bool>> CheckEventSubscriptionAsync(string subscriberToken, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<bool>("checkEventSubscription", new { subscriberToken }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<bool>> UnsubscribeEventsAsync(string subscriberToken, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<bool>("unsubscribeEvents", new { subscriberToken }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<string>> SubscribeStatesAsync(string callbackUrl, string jsonRpcMethodName, TItem[]? items = null, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<string>("subscribeStates", new { callbackUrl, jsonRpcMethodName, items }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<bool>> CheckStatesSubscriptionAsync(string subscriberToken, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<bool>("checkStatesSubscription", new { subscriberToken }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<bool>> UnsubscribeStatesAsync(string subscriberToken, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<bool>("unsubscribeStates", new { subscriberToken }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TExternalEvent>> AddExternalEventAsync(TExternalEvent externalEvent, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TExternalEvent>("addExternalEvent", new { externalEvent }, token, ct);

        /// <inheritdoc />
        public async IAsyncEnumerable<TEvent> GetAllEventsAsync(DateTime? beginTime = null, DateTime? endTime = null, int[]? eventTypes = null, TPersonData[]? persons = null, TEntryPoint[]? entryPoints = null, TSection[]? sections = null, TSectionsGroup[]? sectionsGroups = null, string? token = null, int pageSize = 100, [EnumeratorCancellation] CancellationToken ct = default)
        {
            int offset = 0;
            TOperationResult<TEvent[]>? pageResult;
            do
            {
                pageResult = await GetEventsAsync(beginTime, endTime, eventTypes, offset, pageSize, persons, entryPoints, sections, sectionsGroups, token, ct);
                if (!pageResult.Success || pageResult.OperationResult == null || pageResult.OperationResult.Length == 0)
                    break;
                foreach (var ev in pageResult.OperationResult)
                    yield return ev;
                offset += pageSize;
            } while (pageResult.OperationResult.Length == pageSize);
        }
    }

    // ----- IPersonService -----
    public partial class OrionProClient : IPersonService
    {
        /// <inheritdoc />
        public Task<TOperationResult<TPersonData>> PutPassWithAccLevelsAsync(string cardNo, TPersonData personData, TAccessLevel[] accessLevels, DateTime dateBegin, DateTime dateEnd, string? token = null, int? codeType = null, CancellationToken ct = default)
            => CallMethodAsync<TPersonData>("putPassWithAccLevels", new { cardNo, personData, accessLevels, dateBegin, dateEnd, codeType }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TPersonData>> PutPassWithEntryPointsAsync(string cardNo, TPersonData personData, TEntryPoint[] entryPoints, TAccessZone[] accessZones, DateTime dateBegin, DateTime dateEnd, DateTime timeBegin, DateTime timeEnd, bool accessSaturday, bool accessSunday, bool accessHoliday, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TPersonData>("putPassWithEntryPoints", new { cardNo, personData, entryPoints, accessZones, dateBegin, dateEnd, timeBegin, timeEnd, accessSaturday, accessSunday, accessHoliday }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<string>> BlockPassAsync(string cardNo, bool blocked, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<string>("blockPass", new { cardNo, blocked }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<string[]>> BlockPersonAsync(TPersonData personData, bool blocked, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<string[]>("blockPerson", new { personData, blocked }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<string[]>> BlockPersonByPassAsync(string cardNo, bool blocked, int? codeType = null, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<string[]>("blockPersonByPass", new { cardNo, blocked, codeType }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<string>> DeletePassAsync(string cardNo, int? codeType = null, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<string>("deletePass", new { cardNo, codeType }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TPersonData[]>> GetPersonsAsync(bool withoutPhoto = false, int offset = 0, int count = 0, string[]? filter = null, bool isEmployees = false, bool isVisitors = false, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TPersonData[]>("getPersons", new { withoutPhoto, offset, count, filter, isEmployees, isVisitors }, token, ct, true, $"Persons_{withoutPhoto}_{offset}_{count}_{string.Join("_", filter ?? Array.Empty<string>())}_{isEmployees}_{isVisitors}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<int>> GetPersonsCountAsync(string[]? filter = null, bool isEmployees = false, bool isVisitors = false, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<int>("getPersonsCount", new { filter, isEmployees, isVisitors }, token, ct, true, $"PersonsCount_{string.Join("_", filter ?? Array.Empty<string>())}_{isEmployees}_{isVisitors}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TPersonData[]>> SearchPersonsAsync(string[][] filters, bool withoutPhoto = false, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TPersonData[]>("searchPersons", new { filters, withoutPhoto }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TPersonData>> AddPersonAsync(TPersonData personData, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TPersonData>("addPerson", new { personData }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TPersonData>> UpdatePersonAsync(TPersonData personData, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TPersonData>("updatePerson", new { personData }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<string[]>> DeletePersonAsync(TPersonData personData, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<string[]>("deletePerson", new { personData }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<string[]>> DeletePersonByPassAsync(string cardNo, int? codeType = null, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<string[]>("deletePersonByPass", new { cardNo, codeType }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<string[]>> GetPersonPassListAsync(TPersonData personData, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<string[]>("getPersonPassList", new { personData }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<string[]>> GetPersonPassListByPassAsync(string cardNo, int? codeType = null, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<string[]>("getPersonPassListByPass", new { cardNo, codeType }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TPersonData>> GetPersonByIdAsync(int id, bool withoutPhoto = false, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TPersonData>("getPersonById", new { id, withoutPhoto }, token, ct, true, $"PersonById_{id}_{withoutPhoto}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TPersonData>> GetPersonByPassAsync(string cardNo, bool withoutPhoto = false, int? codeType = null, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TPersonData>("getPersonByPass", new { cardNo, withoutPhoto, codeType }, token, ct, true, $"PersonByPass_{cardNo}_{withoutPhoto}_{codeType}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TPersonData>> GetPersonByExternalIdAsync(string externalId, bool withoutPhoto = false, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TPersonData>("getPersonByExternalId", new { externalId, withoutPhoto }, token, ct, true, $"PersonByExternalId_{externalId}_{withoutPhoto}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TPersonData>> GetPersonByAdditionalExternalIdAsync(string additionalExternalId, bool withoutPhoto = false, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TPersonData>("getPersonByAdditionalExternalId", new { additionalExternalId, withoutPhoto }, token, ct, true, $"PersonByAdditionalExternalId_{additionalExternalId}_{withoutPhoto}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TPersonData>> GetPersonByTabNumberAsync(string tabNum, bool withoutPhoto = false, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TPersonData>("getPersonByTabNumber", new { tabNum, withoutPhoto }, token, ct, true, $"PersonByTabNumber_{tabNum}_{withoutPhoto}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TPersonData[]>> GetPersonsWithEmptyPassListAsync(string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TPersonData[]>("getPersonsWithEmptyPassList", null, token, ct, true, $"PersonsWithEmptyPassList_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TPersonData[]>> GetPersonsForEntryPointAsync(TEntryPoint entryPoint, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TPersonData[]>("getPersonsForEntryPoint", new { entryPoint }, token, ct, true, $"PersonsForEntryPoint_{entryPoint?.Id}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<string>> StopPersonAsync(TPersonData personData, bool stop, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<string>("stopPerson", new { personData, stop }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<string>> StopPersonByPassAsync(string cardNo, bool stop, int? codeType = null, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<string>("stopPersonByPass", new { cardNo, stop, codeType }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TPersonCustomField[]>> GetPersonCustomFieldsAsync(int personId, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TPersonCustomField[]>("getPersonCustomFields", new { personId }, token, ct, true, $"PersonCustomFields_{personId}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TPersonCustomField>> SetPersonCustomFieldValueAsync(int personId, TPersonCustomField field, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TPersonCustomField>("setPersonCustomFieldValue", new { personId, field }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TAbsenceReason[]>> GetAbsenceReasonsAsync(TPersonData person, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TAbsenceReason[]>("getAbsenceReasons", new { person }, token, ct, true, $"AbsenceReasons_{person?.Id}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TAbsenceReason>> AddAbsenceReasonAsync(TAbsenceReason absenceReason, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TAbsenceReason>("addAbsenceReason", new { absenceReason }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TAbsenceReason>> DeleteAbsenceReasonAsync(TAbsenceReason absenceReason, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TAbsenceReason>("deleteAbsenceReason", new { absenceReason }, token, ct);

        /// <inheritdoc />
        public async IAsyncEnumerable<TPersonData> GetAllPersonsAsync(bool withoutPhoto = false, string[]? filter = null, bool isEmployees = false, bool isVisitors = false, string? token = null, int pageSize = 100, [EnumeratorCancellation] CancellationToken ct = default)
        {
            int offset = 0;
            TOperationResult<TPersonData[]>? pageResult;
            do
            {
                pageResult = await GetPersonsAsync(withoutPhoto, offset, pageSize, filter, isEmployees, isVisitors, token, ct);
                if (!pageResult.Success || pageResult.OperationResult == null || pageResult.OperationResult.Length == 0)
                    break;
                foreach (var person in pageResult.OperationResult)
                    yield return person;
                offset += pageSize;
            } while (pageResult.OperationResult.Length == pageSize);
        }
    }

    // ----- IAccessControlService -----
    public partial class OrionProClient : IAccessControlService
    {
        /// <inheritdoc />
        public Task<TOperationResult<TAccessLevel[]>> GetAccessLevelsAsync(int offset = 0, int count = 0, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TAccessLevel[]>("getAccessLevels", new { offset, count }, token, ct, true, $"AccessLevels_{offset}_{count}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<int>> GetAccessLevelsCountAsync(string? token = null, CancellationToken ct = default)
            => CallMethodAsync<int>("getAccessLevelsCount", null, token, ct, true, $"AccessLevelsCount_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TAccessLevel>> GetAccessLevelByIdAsync(int id, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TAccessLevel>("getAccessLevelById", new { id }, token, ct, true, $"AccessLevel_{id}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TAccessZone[]>> GetAccessZonesAsync(string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TAccessZone[]>("getAccessZones", null, token, ct, true, $"AccessZones_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TEntryPoint[]>> GetEntryPointsAsync(int offset = 0, int count = 0, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TEntryPoint[]>("getEntryPoints", new { offset, count }, token, ct, true, $"EntryPoints_{offset}_{count}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<int>> GetEntryPointsCountAsync(string? token = null, CancellationToken ct = default)
            => CallMethodAsync<int>("getEntryPointsCount", null, token, ct, true, $"EntryPointsCount_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TEntryPoint>> GetEntryPointByIdAsync(int id, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TEntryPoint>("getEntryPointById", new { id }, token, ct, true, $"EntryPoint_{id}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TAccessLevel>> CreateAccessLevelAsync(TAccessLevel accessLevel, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TAccessLevel>("createAccessLevel", new { accessLevel }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TAccessLevel>> EditAccessLevelAsync(TAccessLevel accessLevel, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TAccessLevel>("editAccessLevel", new { accessLevel }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TAccessLevel>> DeleteAccessLevelAsync(TAccessLevel accessLevel, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TAccessLevel>("deleteAccessLevel", new { accessLevel }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TAccessLevelItem>> AddAccessLevelItemAsync(TAccessLevel accessLevel, TAccessLevelItem item, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TAccessLevelItem>("addAccessLevelItem", new { accessLevel, item }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TAccessLevelItem>> EditAccessLevelItemAsync(TAccessLevelItem item, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TAccessLevelItem>("editAccessLevelItem", new { item }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<bool>> DeleteAccessLevelItemAsync(TAccessLevelItem item, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<bool>("deleteAccessLevelItem", new { item }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TTimeWindow>> CreateTimeWindowAsync(TTimeWindow timeWindow, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TTimeWindow>("createTimeWindow", new { timeWindow }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TTimeWindow>> GetTimeWindowByIdAsync(int id, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TTimeWindow>("getTimeWindowById", new { id }, token, ct, true, $"TimeWindow_{id}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TTimeWindow>> DeleteTimeWindowAsync(TTimeWindow timeWindow, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TTimeWindow>("deleteTimeWindow", new { timeWindow }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TTimeWindow>> EditTimeWindowAsync(TTimeWindow timeWindow, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TTimeWindow>("editTimeWindow", new { timeWindow }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TTimeWindow[]>> GetTimeWindowsAsync(string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TTimeWindow[]>("getTimeWindows", null, token, ct, true, $"TimeWindows_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TTimeInterval>> AddTimeIntervalAsync(TTimeWindow timeWindow, TTimeInterval timeInterval, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TTimeInterval>("addTimeInterval", new { timeWindow, timeInterval }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TTimeInterval>> DeleteTimeIntervalAsync(TTimeInterval timeInterval, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TTimeInterval>("deleteTimeInterval", new { timeInterval }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TTimeInterval>> EditTimeIntervalAsync(TTimeInterval timeInterval, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TTimeInterval>("editTimeInterval", new { timeInterval }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TKeyData>> GetKeyDataAsync(string cardNo, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TKeyData>("getKeyData", new { cardNo }, token, ct, true, $"KeyData_{cardNo}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TKeyData>> GetKeyDataByIdAsync(int id, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TKeyData>("getKeyDataById", new { id }, token, ct, true, $"KeyDataById_{id}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TKeyData>> UpdateKeyDataAsync(TKeyData keyData, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TKeyData>("updateKeyData", new { keyData }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TKeyData>> AddKeyAsync(TKeyData keyData, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TKeyData>("addKey", new { keyData }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TKeyData>> DeleteKeyAsync(TKeyData keyData, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TKeyData>("deleteKey", new { keyData }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TKeyData[]>> GetKeysAsync(int? codeType = null, int? personId = null, TPersonData[]? persons = null, TAccessLevel[]? accessLevels = null, int offset = 0, int count = 0, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TKeyData[]>("getKeys", new { codeType, personId, persons, accessLevels, offset, count }, token, ct, true, $"Keys_{codeType}_{personId}_{offset}_{count}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<int>> GetKeysCountAsync(int? codeType = null, int? personId = null, TPersonData[]? persons = null, TAccessLevel[]? accessLevels = null, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<int>("getKeysCount", new { codeType, personId, persons, accessLevels }, token, ct, true, $"KeysCount_{codeType}_{personId}_{token}");

        /// <inheritdoc />
        public async IAsyncEnumerable<TAccessLevel> GetAllAccessLevelsAsync(string? token = null, int pageSize = 100, [EnumeratorCancellation] CancellationToken ct = default)
        {
            int offset = 0;
            TOperationResult<TAccessLevel[]>? pageResult;
            do
            {
                pageResult = await GetAccessLevelsAsync(offset, pageSize, token, ct);
                if (!pageResult.Success || pageResult.OperationResult == null || pageResult.OperationResult.Length == 0)
                    break;
                foreach (var al in pageResult.OperationResult)
                    yield return al;
                offset += pageSize;
            } while (pageResult.OperationResult.Length == pageSize);
        }

        /// <inheritdoc />
        public async IAsyncEnumerable<TKeyData> GetAllKeysAsync(int? codeType = null, int? personId = null, TPersonData[]? persons = null, TAccessLevel[]? accessLevels = null, string? token = null, int pageSize = 100, [EnumeratorCancellation] CancellationToken ct = default)
        {
            int offset = 0;
            TOperationResult<TKeyData[]>? pageResult;
            do
            {
                pageResult = await GetKeysAsync(codeType, personId, persons, accessLevels, offset, pageSize, token, ct);
                if (!pageResult.Success || pageResult.OperationResult == null || pageResult.OperationResult.Length == 0)
                    break;
                foreach (var key in pageResult.OperationResult)
                    yield return key;
                offset += pageSize;
            } while (pageResult.OperationResult.Length == pageSize);
        }
    }

    // ----- IDeviceService -----
    public partial class OrionProClient : IDeviceService
    {
        /// <inheritdoc />
        public Task<TOperationResult<TComputer[]>> GetComputersAsync(string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TComputer[]>("getComputers", null, token, ct, true, $"Computers_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TComPort[]>> GetComPortsAsync(string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TComPort[]>("getComPorts", null, token, ct, true, $"ComPorts_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TDevice[]>> GetDevicesAsync(string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TDevice[]>("getDevices", null, token, ct, true, $"Devices_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TDevice>> GetDeviceByIdAsync(int id, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TDevice>("getDeviceById", new { id }, token, ct, true, $"DeviceById_{id}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TDeviceItem[]>> GetDeviceItemsAsync(int deviceId, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TDeviceItem[]>("getDeviceItems", new { deviceId }, token, ct, true, $"DeviceItems_{deviceId}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<int>> GetDeviceItemsCountAsync(int deviceId, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<int>("getDeviceItemsCount", new { deviceId }, token, ct, true, $"DeviceItemsCount_{deviceId}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TDeviceItem>> GetDeviceItemByIdAsync(int id, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TDeviceItem>("getDeviceItemById", new { id }, token, ct, true, $"DeviceItemById_{id}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TSection[]>> GetSectionsAsync(bool isIncludeItems = false, int offset = 0, int count = 0, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TSection[]>("getSections", new { isIncludeItems, offset, count }, token, ct, true, $"Sections_{isIncludeItems}_{offset}_{count}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<int>> GetSectionsCountAsync(string? token = null, CancellationToken ct = default)
            => CallMethodAsync<int>("getSectionsCount", null, token, ct, true, $"SectionsCount_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TSection>> GetSectionByIdAsync(int id, bool isIncludeItems = false, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TSection>("getSectionById", new { id, isIncludeItems }, token, ct, true, $"SectionById_{id}_{isIncludeItems}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TSectionsGroup[]>> GetSectionsGroupsAsync(bool isIncludeItems = false, int offset = 0, int count = 0, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TSectionsGroup[]>("getSectionsGroups", new { isIncludeItems, offset, count }, token, ct, true, $"SectionsGroups_{isIncludeItems}_{offset}_{count}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<int>> GetSectionsGroupsCountAsync(string? token = null, CancellationToken ct = default)
            => CallMethodAsync<int>("getSectionsGroupsCount", null, token, ct, true, $"SectionsGroupsCount_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TSectionsGroup>> GetSectionsGroupByIdAsync(int id, bool isIncludeItems = false, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TSectionsGroup>("getSectionsGroupById", new { id, isIncludeItems }, token, ct, true, $"SectionsGroupById_{id}_{isIncludeItems}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TDeviceItem[]>> GetSectionItemsAsync(TSection section, int offset = 0, int count = 0, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TDeviceItem[]>("getSectionItems", new { section, offset, count }, token, ct, true, $"SectionItems_{section?.Id}_{offset}_{count}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<int>> GetSectionItemsCountAsync(TSection section, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<int>("getSectionItemsCount", new { section }, token, ct, true, $"SectionItemsCount_{section?.Id}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TSection[]>> GetSectionsGroupItemsAsync(TSectionsGroup sectionsGroup, int offset = 0, int count = 0, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TSection[]>("getSectionsGroupItems", new { sectionsGroup, offset, count }, token, ct, true, $"SectionsGroupItems_{sectionsGroup?.Id}_{offset}_{count}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<int>> GetSectionsGroupItemsCountAsync(TSectionsGroup sectionsGroup, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<int>("getSectionsGroupItemsCount", new { sectionsGroup }, token, ct, true, $"SectionsGroupItemsCount_{sectionsGroup?.Id}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TReaderItem[]>> GetReaderItemsAsync(int readerId, int offset = 0, int count = 0, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TReaderItem[]>("getReaderItems", new { readerId, offset, count }, token, ct, true, $"ReaderItems_{readerId}_{offset}_{count}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<int>> GetReaderItemsCountAsync(int readerId, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<int>("getReaderItemsCount", new { readerId }, token, ct, true, $"ReaderItemsCount_{readerId}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TReaderItem>> AddReaderItemAsync(TReaderItem readerItem, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TReaderItem>("addReaderItem", new { readerItem }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<bool>> DeleteReaderItemAsync(TReaderItem readerItem, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<bool>("deleteReaderItem", new { readerItem }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TItem[]>> GetItemsAsync(int offset = 0, int count = 0, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TItem[]>("getItems", new { offset, count }, token, ct, true, $"Items_{offset}_{count}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TItem[]>> GetItemsByTimeOfChangeAsync(DateTime beginTime, DateTime endTime, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TItem[]>("getItemsByTimeOfChange", new { beginTime, endTime }, token, ct, true, $"ItemsByTime_{beginTime}_{endTime}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<int>> GetItemsCountAsync(string? token = null, CancellationToken ct = default)
            => CallMethodAsync<int>("getItemsCount", null, token, ct, true, $"ItemsCount_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TItem>> GetItemByIdAsync(int id, string itemType, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TItem>("getItemById", new { id, itemType }, token, ct, true, $"ItemById_{id}_{itemType}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TRecognitionChannel[]>> GetRecognitionChannelsAsync(int offset = 0, int count = 0, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TRecognitionChannel[]>("getRecognitionChannels", new { offset, count }, token, ct, true, $"RecognitionChannels_{offset}_{count}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<int>> GetRecognitionChannelsCountAsync(string? token = null, CancellationToken ct = default)
            => CallMethodAsync<int>("getRecognitionChannelsCount", null, token, ct, true, $"RecognitionChannelsCount_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TRecognitionChannel>> GetRecognitionChannelByIdAsync(int id, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TRecognitionChannel>("getRecognitionChannelById", new { id }, token, ct, true, $"RecognitionChannelById_{id}_{token}");
    }

    // ----- IVisitService -----
    public partial class OrionProClient : IVisitService
    {
        /// <inheritdoc />
        public Task<TOperationResult<TVisitData[]>> GetVisitsAsync(string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TVisitData[]>("getVisits", null, token, ct, true, $"Visits_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TVisitData>> GetVisitByIdAsync(int id, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TVisitData>("getVisitById", new { id }, token, ct, true, $"VisitById_{id}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TVisitData>> GetVisitByImpersonalPersonIdAsync(int impersonalPersonId, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TVisitData>("getVisitByImpersonalPersonId", new { impersonalPersonId }, token, ct, true, $"VisitByImpersonal_{impersonalPersonId}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TVisitData>> GetVisitByPersonIdAsync(int personId, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TVisitData>("getVisitByPersonId", new { personId }, token, ct, true, $"VisitByPerson_{personId}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TVisitData>> AddVisitAsync(TVisitData visit, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TVisitData>("addVisit", new { visit }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TVisitData>> DeleteVisitAsync(TVisitData visit, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TVisitData>("deleteVisit", new { visit }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TVisitData>> UpdateVisitAsync(TVisitData visit, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TVisitData>("updateVisit", new { visit }, token, ct);
    }

    // ----- IVehicleService -----
    public partial class OrionProClient : IVehicleService
    {
        /// <inheritdoc />
        public Task<TOperationResult<TCarData[]>> GetCarsAsync(string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TCarData[]>("getCars", null, token, ct, true, $"Cars_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TCarData>> GetCarByIdAsync(int id, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TCarData>("getCarById", new { id }, token, ct, true, $"CarById_{id}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TCarData>> AddCarAsync(TCarData car, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TCarData>("addCar", new { car }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TCarData>> DeleteCarAsync(TCarData car, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TCarData>("deleteCar", new { car }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TCarData>> UpdateCarAsync(TCarData car, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TCarData>("updateCar", new { car }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TCarData>> AddPersonCarAsync(TCarData car, TPersonData person, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TCarData>("addPersonCar", new { car, person }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TCarData>> DeletePersonCarAsync(TCarData car, TPersonData person, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TCarData>("deletePersonCar", new { car, person }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TCarData[]>> GetPersonCarsAsync(TPersonData person, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TCarData[]>("getPersonCars", new { person }, token, ct, true, $"PersonCars_{person?.Id}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TPersonData[]>> GetCarPersonsAsync(TCarData car, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TPersonData[]>("getCarPersons", new { car }, token, ct, true, $"CarPersons_{car?.Id}_{token}");
    }

    // ----- IBiometricService -----
    public partial class OrionProClient : IBiometricService
    {
        /// <inheritdoc />
        public Task<TOperationResult<string>> GetBioPrintFromReaderAsync(int deviceId, string printType, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<string>("getBioPrintFromReader", new { deviceId, printType }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<bool>> CancelBioPrintReadingAsync(int deviceId, string printType, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<bool>("cancelBioPrintReading", new { deviceId, printType }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<string>> ConvertPinToTouchMemoryAsync(string pin, CancellationToken ct = default)
            => CallMethodAsync<string>("convertPinToTouchMemory", new { pin }, null, ct);

        /// <inheritdoc />
        public Task<TOperationResult<string>> ConvertImageToBioTemplateAsync(byte[] image, CancellationToken ct = default)
            => CallMethodAsync<string>("convertImageToBioTemplate", new { image }, null, ct);

        /// <inheritdoc />
        public Task<TOperationResult<string>> GetPinFromTouchMemoryAsync(string code, CancellationToken ct = default)
            => CallMethodAsync<string>("getPinFromTouchMemory", new { code }, null, ct);
    }

    // ----- IOrganizationService -----
    public partial class OrionProClient : IOrganizationService
    {
        /// <inheritdoc />
        public Task<TOperationResult<TCompany[]>> GetCompaniesAsync(bool isEmployees = false, bool isVisitors = false, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TCompany[]>("getCompanies", new { isEmployees, isVisitors }, token, ct, true, $"Companies_{isEmployees}_{isVisitors}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TCompany[]>> SearchCompanyAsync(string name, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TCompany[]>("searchCompany", new { name }, token, ct, true, $"SearchCompany_{name}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TCompany>> GetCompanyByIdAsync(int id, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TCompany>("getCompanyById", new { id }, token, ct, true, $"CompanyById_{id}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TCompany>> CreateCompanyAsync(TCompany company, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TCompany>("createCompany", new { company }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TCompany>> UpdateCompanyAsync(TCompany company, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TCompany>("updateCompany", new { company }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TCompany>> DeleteCompanyAsync(TCompany company, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TCompany>("deleteCompany", new { company }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TDepartment[]>> GetDepartmentsAsync(string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TDepartment[]>("getDepartments", null, token, ct, true, $"Departments_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TDepartment[]>> SearchDepartmentAsync(string name, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TDepartment[]>("searchDepartment", new { name }, token, ct, true, $"SearchDepartment_{name}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TDepartment>> GetDepartmentByIdAsync(int id, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TDepartment>("getDepartmentById", new { id }, token, ct, true, $"DepartmentById_{id}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TDepartment>> CreateDepartmentAsync(TDepartment department, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TDepartment>("createDepartment", new { department }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TDepartment>> UpdateDepartmentAsync(TDepartment department, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TDepartment>("updateDepartment", new { department }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TDepartment>> DeleteDepartmentAsync(TDepartment department, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TDepartment>("deleteDepartment", new { department }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TPosition[]>> GetPositionsAsync(string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TPosition[]>("getPositions", null, token, ct, true, $"Positions_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TPosition[]>> SearchPositionAsync(string name, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TPosition[]>("searchPosition", new { name }, token, ct, true, $"SearchPosition_{name}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TPosition>> GetPositionByIdAsync(int id, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TPosition>("getPositionById", new { id }, token, ct, true, $"PositionById_{id}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TPosition>> CreatePositionAsync(TPosition position, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TPosition>("createPosition", new { position }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TPosition>> UpdatePositionAsync(TPosition position, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TPosition>("updatePosition", new { position }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TPosition>> DeletePositionAsync(TPosition position, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TPosition>("deletePosition", new { position }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TExitGroup[]>> GetExitGroupsAsync(string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TExitGroup[]>("getExitGroups", null, token, ct, true, $"ExitGroups_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TExitGroup[]>> SearchExitGroupAsync(string name, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TExitGroup[]>("searchExitGroup", new { name }, token, ct, true, $"SearchExitGroup_{name}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TExitGroup>> GetExitGroupByIdAsync(int id, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TExitGroup>("getExitGroupById", new { id }, token, ct, true, $"ExitGroupById_{id}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TExitGroup>> CreateExitGroupAsync(TExitGroup exitGroup, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TExitGroup>("createExitGroup", new { exitGroup }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TExitGroup>> UpdateExitGroupAsync(TExitGroup exitGroup, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TExitGroup>("updateExitGroup", new { exitGroup }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TExitGroup>> DeleteExitGroupAsync(TExitGroup exitGroup, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TExitGroup>("deleteExitGroup", new { exitGroup }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TRoom[]>> GetRoomsAsync(string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TRoom[]>("getRooms", null, token, ct, true, $"Rooms_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TRoom[]>> SearchRoomAsync(string name, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TRoom[]>("searchRoom", new { name }, token, ct, true, $"SearchRoom_{name}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TRoom>> GetRoomByIdAsync(int id, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TRoom>("getRoomById", new { id }, token, ct, true, $"RoomById_{id}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TRoom>> CreateRoomAsync(TRoom room, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TRoom>("createRoom", new { room }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TRoom>> UpdateRoomAsync(TRoom room, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TRoom>("updateRoom", new { room }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TRoom>> DeleteRoomAsync(TRoom room, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TRoom>("deleteRoom", new { room }, token, ct);
    }

    // ----- IChangeLogService -----
    public partial class OrionProClient : IChangeLogService
    {
        /// <inheritdoc />
        public Task<TOperationResult<TDbChangeLogItem[]>> GetChangedAccessLevelsAsync(DateTime beginTime, DateTime endTime, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TDbChangeLogItem[]>("getChangedAccessLevels", new { beginTime, endTime }, token, ct, true, $"ChangedAccessLevels_{beginTime}_{endTime}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TDbChangeLogItem[]>> GetChangedAccessLevelItemsAsync(DateTime beginTime, DateTime endTime, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TDbChangeLogItem[]>("getChangedAccessLevelItems", new { beginTime, endTime }, token, ct, true, $"ChangedAccessLevelItems_{beginTime}_{endTime}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TDbChangeLogItem[]>> GetChangedTimeWindowsAsync(DateTime beginTime, DateTime endTime, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TDbChangeLogItem[]>("getChangedTimeWindows", new { beginTime, endTime }, token, ct, true, $"ChangedTimeWindows_{beginTime}_{endTime}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TDbChangeLogItem[]>> GetChangedTimeIntervalsAsync(DateTime beginTime, DateTime endTime, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TDbChangeLogItem[]>("getChangedTimeIntervals", new { beginTime, endTime }, token, ct, true, $"ChangedTimeIntervals_{beginTime}_{endTime}_{token}");
    }

    // ----- IAuthService -----
    public partial class OrionProClient : IAuthService
    {
        /// <inheritdoc />
        public Task<TOperationResult<string>> GetLoginTokenAsync(string login, string md5Passw, CancellationToken ct = default)
            => CallMethodAsync<string>("getLoginToken", new { login, md5Passw }, null, ct);

        /// <inheritdoc />
        public Task<TOperationResult<string>> ExtendTokenExpirationAsync(string token, CancellationToken ct = default)
            => CallMethodAsync<string>("extendTokenExpiration", new { token }, null, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TItem[]>> GetItemsForLoginAsync(string token, string login, TItem[]? items = null, CancellationToken ct = default)
            => CallMethodAsync<TItem[]>("getItemsForLogin", new { token, login, items }, null, ct, true, $"ItemsForLogin_{login}_{token}");
    }

    // ----- IControlService -----
    public partial class OrionProClient : IControlService
    {
        /// <inheritdoc />
        public Task<TOperationResult<TItem[]>> ControlItemsAsync(string token, TItem[] items, int command, int action = 0, int? personId = null, int? passwordId = null, CancellationToken ct = default)
            => CallMethodAsync<TItem[]>("controlItems", new { token, items, command, action, personId, passwordId }, null, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TItemADCValue[]>> GetADCValuesAsync(DateTime beginTime, DateTime endTime, TItem[] items, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TItemADCValue[]>("getADCValues", new { beginTime, endTime, items }, token, ct, true, $"ADCValues_{beginTime}_{endTime}_{string.Join("_", items ?? Array.Empty<TItem>())}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TScript[]>> GetScriptsAsync(string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TScript[]>("getScripts", null, token, ct, true, $"Scripts_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TAbsenceReasonType[]>> GetAbsenceReasonTypesAsync(string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TAbsenceReasonType[]>("getAbsenceReasonTypes", null, token, ct, true, $"AbsenceReasonTypes_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TAbsenceReasonType>> GetAbsenceReasonTypeByIdAsync(int id, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TAbsenceReasonType>("getAbsenceReasonTypeById", new { id }, token, ct, true, $"AbsenceReasonTypeById_{id}_{token}");

        /// <inheritdoc />
        public Task<TOperationResult<TAbsenceReasonType>> AddAbsenceReasonTypeAsync(TAbsenceReasonType absenceReasonType, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TAbsenceReasonType>("addAbsenceReasonType", new { absenceReasonType }, token, ct);

        /// <inheritdoc />
        public Task<TOperationResult<TAbsenceReasonType>> DeleteAbsenceReasonTypeAsync(TAbsenceReasonType absenceReasonType, string? token = null, CancellationToken ct = default)
            => CallMethodAsync<TAbsenceReasonType>("deleteAbsenceReasonType", new { absenceReasonType }, token, ct);
    }
}