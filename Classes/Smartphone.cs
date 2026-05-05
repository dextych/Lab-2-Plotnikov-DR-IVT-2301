using System.Collections.Generic;

namespace PhoneApp.Classes
{
    public class Smartphone : Phone
    {
        private double internetTraffic;
        private List<string> installedApps;
        private static readonly List<string> availableApps = new List<string>
        {
            "Telegram", "WhatsApp", "Viber", "YouTube", "Instagram",
            "TikTok", "Spotify", "Google Maps", "Gmail", "Facebook"
        };

        public double InternetTraffic
        {
            get { return internetTraffic; }
            set { internetTraffic = value; }
        }

        public List<string> InstalledApps
        {
            get { return installedApps; }
            set { installedApps = value; }
        }

        public static List<string> AvailableApps
        {
            get { return availableApps; }
        }

        public Smartphone() : base()
        {
            internetTraffic = 5000.0;
            installedApps = new List<string>();
        }

        public Smartphone(string model, string number, decimal balance, double traffic) : base(model, number, balance)
        {
            internetTraffic = traffic;
            installedApps = new List<string>();
        }
        
        public Smartphone(Smartphone other) : base(other)
        {
            this.internetTraffic = other.internetTraffic;
            this.installedApps = new List<string>(other.installedApps);
        }

        public override string GetNumberInfo()
        {
            return $"Смартфон {Model}, номер: {Number}";
        }

        public override string CheckBalance()
        {
            return $"Баланс смартфона {Model}: {Balance} руб.\nОстаток трафика: {internetTraffic} МБ";
        }

        public override string ShowInfo()
        {
            string apps = installedApps.Count == 0 ? "нет" : string.Join(", ", installedApps);
            return $"Смартфон\nМодель: {Model}\nНомер: {Number}\nБаланс: {Balance} руб.\nТрафик: {internetTraffic} МБ\nПриложения: {apps}";
        }

        public string InstallApp(string appName)
        {
            if (!availableApps.Contains(appName))
                return $"Ошибка: Приложение '{appName}' не найдено в магазине!";

            if (installedApps.Contains(appName))
                return $"Ошибка: Приложение '{appName}' уже установлено!";

            if (installedApps.Count >= 50)
                return "Ошибка: Достигнут лимит установленных приложений (50)!";

            installedApps.Add(appName);
            return $"Успех: Приложение '{appName}' установлено! Всего: {installedApps.Count}/50";
        }

        public string UseInternet(string contentType, double mb)
        {
            double coefficient = 1.0;
            if (contentType == "текст") coefficient = 0.5;
            else if (contentType == "аудио") coefficient = 1.5;
            else if (contentType == "видео") coefficient = 3.0;

            double spent = mb * coefficient;

            if (spent <= internetTraffic)
            {
                internetTraffic -= spent;
                return $"Списано {spent} МБ за {contentType}. Остаток: {internetTraffic} МБ";
            }
            else
            {
                return $"Недостаточно трафика! Нужно: {spent} МБ, доступно: {internetTraffic} МБ";
            }
        }
    }
}