namespace kpr_portable
{
    public partial class MainPage : ContentPage
    {
        LocalStorage storage = new LocalStorage();
        public MainPage()
        {
            InitializeComponent();
            storage.InitFiles();
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            string tableName = (sender as Button).Text.ToString();            
            TableItem table = await storage.LoadFile<TableItem>(tableName);
            if (table != null)            
                await Navigation.PushModalAsync(new NewPage1(table, storage));
            else
            {
                table = new TableItem { tableName = tableName, numTable = GetNumber(tableName) };
                await Navigation.PushModalAsync(new NewPage1(table, storage));
            }
            
        }

        private decimal GetNumber(string tableName)
        {
            if (tableName == "Бар") return 0;
            // Извлекаем номер из "Стол №1"
            var match = System.Text.RegularExpressions.Regex.Match(tableName, @"\d+");
            return match.Success ? decimal.Parse(match.Value) : 0;
        }
        private async void ActiveOrdersBtn_Clicked(object sender, EventArgs e)
        {
            // Собираем все активные заказы со всех столов
            var allActiveOrders = new List<(TableItem table, OrderObject order)>();

            for (int i = 1; i <= 9; i++)
            {
                var table = await storage.LoadFile<TableItem>($"Стол №{i}");
                if (table?.orders != null)
                {
                    foreach (var order in table.orders.Where(o => !o.doneOrder))
                    {
                        allActiveOrders.Add((table, order));
                    }
                }
            }

            // Добавляем бар
            var barTable = await storage.LoadFile<TableItem>("Бар");
            if (barTable?.orders != null)
            {
                foreach (var order in barTable.orders.Where(o => !o.doneOrder))
                {
                    allActiveOrders.Add((barTable, order));
                }
            }

            if (!allActiveOrders.Any())
            {
                await DisplayAlert("Активные заказы", "Нет активных заказов", "OK");
                return;
            }

            // Формируем кнопки
            var buttons = allActiveOrders.Select(x => $"{x.table.tableName} Заказ №{x.order.orderNum}").ToList();

            string result = await DisplayActionSheet("Активные заказы", "Отмена", null, buttons.ToArray());

            if (result != null && result != "Отмена")
            {
                // Находим выбранный заказ
                var selected = allActiveOrders.FirstOrDefault(x => $"{x.table.tableName} Заказ №{x.order.orderNum}" == result);
                if (selected.table != null && selected.order != null)
                {
                    var tablePage = new TablePage(selected.order, storage, selected.table);
                    await Navigation.PushModalAsync(tablePage);
                }
            }
        }
    }
}
