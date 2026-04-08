namespace kt15_blazor_dark.Services;

public sealed class LocalizationService
{
    private readonly Dictionary<string, Dictionary<string, string>> _resources = new()
    {
        ["ru"] = new()
        {
            ["appTitle"] = "Учебный Blazor сайт",
            ["homeTitle"] = "Главная",
            ["clickerTask"] = "Часть 1. Кликер",
            ["navigationTask"] = "Часть 2. Навигация",
            ["switchLanguage"] = "Сменить язык",
            ["studentHeader"] = "Компонент студента",
            ["currentRoute"] = "Текущий маршрут",
            ["productsTitle"] = "Товары",
            ["servicesTitle"] = "Услуги",
            ["category"] = "Категория",
            ["all"] = "все",
            ["notFound"] = "Страница не найдена",
            ["goHome"] = "На главную"
        },
        ["en"] = new()
        {
            ["appTitle"] = "Blazor Training Site",
            ["homeTitle"] = "Home",
            ["clickerTask"] = "Part 1. Clicker",
            ["navigationTask"] = "Part 2. Navigation",
            ["switchLanguage"] = "Switch language",
            ["studentHeader"] = "Student component",
            ["currentRoute"] = "Current route",
            ["productsTitle"] = "Products",
            ["servicesTitle"] = "Services",
            ["category"] = "Category",
            ["all"] = "all",
            ["notFound"] = "Page not found",
            ["goHome"] = "Go home"
        }
    };

    public string CurrentLanguage { get; private set; } = "ru";

    public event Action? LanguageChanged;

    public string this[string key]
    {
        get
        {
            if (_resources.TryGetValue(CurrentLanguage, out var group) &&
                group.TryGetValue(key, out var value))
            {
                return value;
            }

            return key;
        }
    }

    public void ToggleLanguage()
    {
        CurrentLanguage = CurrentLanguage == "ru" ? "en" : "ru";
        LanguageChanged?.Invoke();
    }
}
