namespace kpr_portable;

public partial class NewPage1 : ContentPage
{   

	TableItem currentTable;
    LocalStorage storage;
    bool isEditMode = false;
    OrderObject editingOrder;
    List<Item> currentDisplayMenu = [];
    public NewPage1(TableItem item, LocalStorage str)
	{
		InitializeComponent();
        this.currentTable = item;
        this.storage = str;
        nameLabel.Text = currentTable.tableName.ToString();
        countOrders();
	}
    public NewPage1(TableItem item, LocalStorage storage, OrderObject editOrder)
    {
        InitializeComponent();
        this.currentTable = item;
        this.storage = storage;
        this.isEditMode = true; // ← устанавливаем флаг
        this.editingOrder = editOrder; // ← сохраняем заказ
        nameLabel.Text = currentTable.tableName.ToString();

        RestoreOrderItems(editOrder);
        countOrders();
    }

    private void RestoreOrderItems(OrderObject order)
    {
        // Сбрасываем все количества
        clearAll();

        // Восстанавливаем из заказа
        foreach (var orderItem in order.items)
        {
            var menuItem = FindItemByName(orderItem.Name);
            if (menuItem != null)
                menuItem.Quantity = orderItem.Quantity;
        }
    }

    List<Item> saladMenu = [
		new Item("Флибустьерский", 400),
        new Item("Фрегат", 400),
        new Item("Бухта", 400),
        new Item("Цезарь кур.", 400),
        new Item("Цезарь крев.", 450),
    ];
	List<Item> hotMenu = [
		new Item("Фришка", 150),
        new Item("Дольки", 200),
        new Item("Гренки", 200),
		new Item("Суецидники", 250),
        new Item("Кольца", 300),
        new Item("Кур порн", 350),
        new Item("Палки сыра", 350),
        new Item("Крылья", 400),
        new Item("Креветули", 450),
        ];
	List<Item> coldMenu = [
        new Item("Овощи", 200),
        new Item("Фрукты", 300),
        new Item("Сыры", 400),
        new Item("Мясы", 400),
        new Item("Ростбиф", 450),
        ];
	List<Item> hothotMenu = [
        new Item("Беконьер", 400),
        new Item("Шримпланка", 400),
        new Item("Гавайяк", 400),
        new Item("ОТбивня", 500),
        ];
    List<Item> soupMenu = [
        new Item("Утопцы", 250),
        new Item("Солянка", 300)
        ];
    List<Item> shotMenu = [
        new Item("Алые паруса", 450),
        new Item("Синяя чайка", 450),
        new Item("Пьяный матрос", 450),
        new Item("Райский отстров", 450),
        new Item("Голландец", 450),
        new Item("Жемчужина", 450),
        new Item("Кап. Барбосса", 450),
        new Item("Джон Сильвер", 450),
        new Item("Доктор Ливси", 450),
        new Item("Дейви Джонс", 450),
        new Item("Слепой Пью", 450),
        new Item("Джим Хокинс", 450),
        ];
    List<Item> rumMenu = [
        new Item("Куба", 300),
        new Item("Гавайи", 300),
        new Item("Грог", 300),
        new Item("Мохито", 350),
        new Item("ПинаКолада", 400),
        new Item("Зооомби", 400),
        new Item("Ураган", 400),
        new Item("Малин. закат", 400),
        new Item("Кайпиринья", 400),
        new Item("Лаванд. дайкири", 450),
        new Item("Никербокер", 450),
        new Item("Плантатор", 500),
        new Item("Старина дрейк", 500),
        new Item("Длинный чай", 700),
        ];
    List<Item> strongMenu = [
        new Item("Пиастры", 400),
        new Item("БУМ!", 500),
        new Item("Егерь-Бомба", 700),
        new Item("Переливание", 700),
        new Item("Зеленая Фея", 700),
        new Item("НА АБОРДАЖ!", 1500),
        ];
    List<Item> beerMenu = [
        new Item("Лагер", 250),
        new Item("Пшеничка", 300),
        new Item("Стаут", 300),
        new Item("Гостевой", 350),
    ];
    List<Item> noAlcoMenu = [
        new Item("Лимонад", 150),
        new Item("Пиво нулевка", 150),
        new Item("Сок 1л.", 300),
        new Item("Содовая 1.5л", 200),
        new Item("Газировка 1.5л", 300),
        new Item("Адреналайн", 250),
        new Item("Чайник чая", 300),
        ];
    List<Item> strongstrongMenu = [
        new Item("Настойка", 200),
        new Item("Водка", 150),
        new Item("Коньяк", 300),
        new Item("Виски", 300),
        new Item("Бурбон", 400),
        new Item("Джин", 300),
        new Item("Ром", 300),
        new Item("Текила", 350),
        new Item("Ликер", 350),
        new Item("Егерь", 450),
        new Item("Абсент, самбука", 400),
        new Item("Мартини", 450),
        new Item("Вино", 900),
        new Item("Шампанское", 600),
        ];
    List<Item> saleMenu = [
        new Item("Блюдо дня", 250),
        new Item("Пятничный сет", 600),
        ];
    List<Item> customMenu = [

        ];
    private List<List<Item>> getItems()
    {
        return [saladMenu, hotMenu, coldMenu, hothotMenu, soupMenu, shotMenu, rumMenu, strongMenu, beerMenu, noAlcoMenu, strongstrongMenu, saleMenu, customMenu];
    }
	private void fetchMenu(List<Item> list)
    {
        currentDisplayMenu = list;
        menuLayout.Children.Clear();
		HorizontalStackLayout bothSides = new HorizontalStackLayout() ;
		VerticalStackLayout namesSide = new VerticalStackLayout() { VerticalOptions = LayoutOptions.Center, HorizontalOptions = LayoutOptions.Start, Padding = 2.5, Spacing = 7.5 };
		VerticalStackLayout buttonSide = new VerticalStackLayout() { VerticalOptions = LayoutOptions.Center, HorizontalOptions = LayoutOptions.End, Padding = 2.5, Spacing = 7.5 };
		bothSides.Children.Add(namesSide);
		bothSides.Children.Add(buttonSide);
        foreach (Item item in list)
		{
            HorizontalStackLayout firstSide = new HorizontalStackLayout() { HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center };
			firstSide.Children.Add(new Label { Text = item.Name, FontSize = 14, VerticalOptions = LayoutOptions.Center, TextColor = Colors.GhostWhite, Margin = new Thickness(15, 10, 5, 10) });
			firstSide.Children.Add(new Label { Text = item.Price.ToString(), FontSize = 14, VerticalOptions = LayoutOptions.Center, TextColor = Colors.GhostWhite, Margin = new Thickness(5, 10, 5, 10) });
            Label amountLabel = new Label { Text = item.Quantity.ToString(), FontSize = 14, VerticalOptions = LayoutOptions.Center, TextColor = Colors.GhostWhite, Margin = new Thickness(15, 0, 15, 0) };
            Button minus = new Button { Text = "-", FontSize = 14, Padding = -10 };
			minus.Clicked += (sender,  e) => { item.decAmount(); amountLabel.Text = item.getQuant().ToString();};
            HorizontalStackLayout secondSide = new HorizontalStackLayout() { HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center };
            secondSide.Children.Add(minus);
            secondSide.Children.Add(amountLabel);
			Button plus = new Button { Text = "+", FontSize = 14, Padding = -10 };
			plus.Clicked += (sender, e) => { item.addAmount(); amountLabel.Text = item.getQuant().ToString();};
            secondSide.Children.Add(plus);
			namesSide.Children.Add(firstSide);
			buttonSide.Children.Add(secondSide);
        }		
		menuLayout.Children.Add(bothSides);
	}

    private void saladBtn_Clicked(object sender, EventArgs e)
    {
		fetchMenu(saladMenu);
    }

    private void hotsBtn_Clicked(object sender, EventArgs e)
    {
		fetchMenu(hotMenu);
    }

    private void coldsBtn_Clicked(object sender, EventArgs e)
    {
		fetchMenu(coldMenu);
    }

    private void hothBtn_Clicked(object sender, EventArgs e)
    {
		fetchMenu(hothotMenu);
    }

    private async void sumBtn_Clicked(object sender, EventArgs e)
    {
        var orderItems = getList();

        if (!orderItems.Any())
        {
            await DisplayAlert("Внимание", "Заказ пуст. Добавьте блюда.", "OK");
            return;
        }

        var selectedItems = getList();

        if (!selectedItems.Any())
        {
            await DisplayAlert("Выбранные блюда", "Ничего не выбрано", "OK");
            return;
        }

        // Группируем по категориям для удобства
        string details = "📋 ВЫБРАННЫЕ БЛЮДА:\n\n";
        decimal total = 0;

        // Проходим по всем категориям
        var allMenus = getItems();
        var menuNames = new List<string> { "Салаты", "Горячие закуски", "Холодные закуски", "Горячие блюда",
                                        "Похлебать", "Сеты шотов", "Ромовое", "Убойные штучки",
                                        "Пиво на кранах", "Безалкогольные", "Покрепче", "Акционное", "Пользовательские" };

        for (int i = 0; i < allMenus.Count; i++)
        {
            var menu = allMenus[i];
            var itemsInMenu = menu.Where(item => item.Quantity > 0).ToList();

            if (itemsInMenu.Any())
            {
                details += $"━━━ {menuNames[i]} ━━━\n";
                foreach (var item in itemsInMenu)
                {
                    details += $"  • {item.Name} x{item.Quantity} = {item.Price * item.Quantity} ₽\n";
                    total += item.Price * item.Quantity;
                }
                details += "\n";
            }
        }

        details += $"━━━━━━━━━━━━━━━━━━━━━\n💰 ИТОГО: {total} ₽";

        bool confirmed = await DisplayAlert("Подтверждение заказа", details, "Да", "Отмена");

        if (confirmed)
        {
            if (isEditMode && editingOrder != null)
            {
                // Режим редактирования - обновляем существующий заказ
                editingOrder.items.Clear();
                foreach (var item in orderItems)
                {
                    editingOrder.items.Add(new OrderItem(item.getName(), item.getPrice(), item.getQuant()));
                }
                editingOrder.getCheck(); // обновляем статус

                storage.SaveFile(currentTable);

                // Закрываем страницу редактирования
                await Navigation.PopModalAsync();
            }
            else
            {
                // Режим нового заказа
                OrderObject order = new OrderObject(currentTable.numTable, orderItems, currentTable.newOrderNum());
                currentTable.addOrder(order);
                storage.SaveFile(currentTable);

                var tablePage = new TablePage(order, storage, currentTable);
                tablePage.Disappearing += (s, e) => countOrders();
                await Navigation.PushModalAsync(tablePage);

                clearAll();
                countOrders();
            }
        }
    }

    private List<Item> getList() 
    { 
        List<Item> finalList = new List<Item>();
        foreach(List<Item> list in getItems())
            fillList(finalList, list);
        return finalList;
    }
    private void fillList(List<Item> list, List<Item> items)
    {
        foreach (Item item in items)
            if (item.Quantity > 0)
                list.Add(item);
    }
    private void clearAll()
    {
        List<List<Item>> list = getItems();
        for (int i = 0; i < list.Count; i++)
            foreach (Item item in list[i])
                item.Quantity = 0;
        
    
        menuLayout.Children.Clear();
        countOrders();
    }
    private async void clearBtn_Clicked(object sender, EventArgs e)
    {

        if (await DisplayAlert(
            "Подтверждение",
            "Очистить стол?",
            "Да",
            "Нет"
            ))        
            clearAll();        
    }

    private async void backBtn_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }

    private void countOrders() {
        decimal counterPlus = 0, counterMinus = 0;
        foreach(OrderObject obj in currentTable.orders)
            if(!obj.doneOrder)
                counterPlus++;
            else
                counterMinus++;
        if (counterPlus > 0)
            ordersBtn.IsEnabled = true;
        else ordersBtn.IsEnabled = false;
        if (counterMinus > 0)
            doneBtn.IsEnabled = true;
        else doneBtn.IsEnabled = false;
            ordersBtn.Text = $"Активные заказы: {counterPlus}";
        doneBtn.Text = $"Выполненные заказы: {counterMinus}";
    }

    private async void ordersBtn_Clicked(object sender, EventArgs e)
    {
        if (currentTable?.orders == null)
            return;

        var activeOrders = currentTable.orders.Where(o => !o.doneOrder).ToList();
        if (!activeOrders.Any())
        {
            await DisplayAlert("Информация", "Нет активных заказов", "OK");
            return;
        }

        var buttons = activeOrders.Select(o => $"Заказ №{o.orderNum}").ToArray();
        string result = await DisplayActionSheet("Выберите заказ", "Отмена", null, buttons);

        if (result != null && result != "Отмена")
        {
            var orderNum = decimal.Parse(result.Replace("Заказ №", ""));
            var selectedOrder = activeOrders.First(o => o.orderNum == orderNum);
            var tablePage = new TablePage(selectedOrder, storage, currentTable);
            tablePage.Disappearing += (s, e) => countOrders();
            await Navigation.PushModalAsync(tablePage);
        }
    }
    
    private async void doneBtn_Clicked(object sender, EventArgs e)
    {
        var doneOrders = currentTable.orders.Where(o => o.doneOrder).ToList();

        if (!doneOrders.Any())
        {
            await DisplayAlert("Информация", "Нет выполненных заказов", "OK");
            return;
        }

        var buttons = doneOrders.Select(o => $"Заказ №{o.orderNum}").ToList();
        buttons.Add("Удалить все выполненные заказы");

        string result = await DisplayActionSheet("Выберите заказ", "Отмена", null, buttons.ToArray());

        if (result == null || result == "Отмена")
            return;

        if (result == "Удалить все выполненные заказы")
        {
            bool confirm = await DisplayAlert("Подтверждение",
                "Удалить все выполненные заказы?",
                "Да", "Нет");

            if (confirm)
            {
                currentTable.orders = currentTable.orders.Where(o => !o.doneOrder).ToList();
                storage.SaveFile(currentTable);
                countOrders();
                await DisplayAlert("Успешно", "Все выполненные заказы удалены", "OK");
            }
        }
        else
        {
            var orderNum = decimal.Parse(result.Replace("Заказ №", ""));
            var selectedOrder = doneOrders.First(o => o.orderNum == orderNum);
            var table = new TablePage(selectedOrder, storage, currentTable);
            table.Disappearing += (s, e) => countOrders();
            await Navigation.PushModalAsync(table);
        }
    }

    private void soupBtn_Clicked(object sender, EventArgs e)
    {
        fetchMenu(soupMenu);
    }

    private void shotsBtn_Clicked(object sender, EventArgs e)
    {
        fetchMenu(shotMenu);
    }

    private void rumBtn_Clicked(object sender, EventArgs e)
    {
        fetchMenu(rumMenu);
    }

    private void shitBtn_Clicked(object sender, EventArgs e)
    {
        fetchMenu(strongMenu);
    }

    private void beerBtn_Clicked(object sender, EventArgs e)
    {
        fetchMenu(beerMenu);
    }

    private void freebeerBtn_Clicked(object sender, EventArgs e)
    {
        fetchMenu(noAlcoMenu);
    }

    private void strongBtn_Clicked(object sender, EventArgs e)
    {
        fetchMenu(strongstrongMenu);
    }

    private void saleBtn_Clicked(object sender, EventArgs e)
    {
        fetchMenu(saleMenu);
    }

    private void custimBtn_Clicked(object sender, EventArgs e)
    {
        fetchCustom();
    }
    private VerticalStackLayout createCustomForm()
    {
        VerticalStackLayout mainLayout = new VerticalStackLayout();
        HorizontalStackLayout layout = new HorizontalStackLayout() { HorizontalOptions = LayoutOptions.StartAndExpand};
        Entry nameEntry = new Entry()
        {
            Placeholder = "Название",
            PlaceholderColor = Colors.DimGray,
            FontSize = 14,
            TextColor = Colors.Gainsboro
        };
        Entry priceEntry = new Entry()
        {
            Placeholder = "Цена",
            PlaceholderColor = Colors.DimGray,
            FontSize = 14,
            Keyboard = Keyboard.Numeric,
            TextColor = Colors.Gainsboro
        };
        Entry amountEntry = new Entry()
        {
            Placeholder = "Количество",
            PlaceholderColor = Colors.DimGray,
            FontSize = 14,
            Keyboard = Keyboard.Numeric,
            HorizontalOptions = LayoutOptions.End,
            TextColor = Colors.Gainsboro
        };
        layout.Children.Add(nameEntry);
        layout.Children.Add(priceEntry);
        layout.Children.Add(amountEntry);
        mainLayout.Children.Add(layout);
        Button addCustomBtn = new Button
        {
            Text = "Добавить в заказ"
        };
        addCustomBtn.Clicked += (s, e) => {
            customMenu.Add(new Item(nameEntry.Text, Decimal.Parse(priceEntry.Text), Decimal.Parse(amountEntry.Text)));
            fetchCustom();
        };
        mainLayout.Children.Add(addCustomBtn);
        return mainLayout;
    }
    private void fetchCustom()
    {
        menuLayout.Children.Clear();
        if (customMenu.Count > 0)
            fetchMenu(customMenu);
        menuLayout.Children.Add(createCustomForm());
    }
    private Item? FindItemByName(string name)
    {
        foreach (var menu in getItems())
        {
            var item = menu.FirstOrDefault(i => i.Name == name);
            if (item != null) return item;
        }
        return null;
    }

    public List<Item> GetCurrentOrderItems()
    {
        List<Item> items = new List<Item>();
        foreach (var menu in getItems())
            foreach (var item in menu)
                if (item.Quantity > 0)
                    items.Add(new Item(item.Name, item.Price, item.Quantity));
        return items;
    }

    private async void selectedBtn_Clicked(object sender, EventArgs e)
    {
        var selectedItems = getList();

        if (!selectedItems.Any())
        {
            await DisplayAlert("Внимание", "Ничего не выбрано", "OK");
            return;
        }

        // Очищаем menuLayout и заполняем выбранными блюдами
        menuLayout.Children.Clear();

        HorizontalStackLayout bothSides = new HorizontalStackLayout();
        VerticalStackLayout namesSide = new VerticalStackLayout() { VerticalOptions = LayoutOptions.Fill, HorizontalOptions = LayoutOptions.Start, Padding = 2.5, Spacing = 7.5 };
        VerticalStackLayout buttonSide = new VerticalStackLayout() { VerticalOptions = LayoutOptions.Center, HorizontalOptions = LayoutOptions.End, Padding = 2.5, Spacing = 7.5 };

        bothSides.Children.Add(namesSide);
        bothSides.Children.Add(buttonSide);

        decimal total = 0;

        foreach (Item item in selectedItems)
        {
            // Левая сторона: название и цена
            HorizontalStackLayout firstSide = new HorizontalStackLayout() { HorizontalOptions = LayoutOptions.Center };
            firstSide.Children.Add(new Label
            {
                Text = item.Name,
                FontSize = 18,
                VerticalOptions = LayoutOptions.Center,
                TextColor = Colors.GhostWhite,
                Margin = new Thickness(15, 10, 5, 10)
            });
            firstSide.Children.Add(new Label
            {
                Text = item.Price.ToString(),
                FontSize = 18,
                VerticalOptions = LayoutOptions.Center,
                TextColor = Colors.GhostWhite,
                Margin = new Thickness(5, 10, 5, 10)
            });

            // Правая сторона: кнопки +/-
            Label amountLabel = new Label
            {
                Text = item.Quantity.ToString(),
                FontSize = 18,
                VerticalOptions = LayoutOptions.Center,
                TextColor = Colors.GhostWhite,
                Margin = new Thickness(15, 0, 15, 0)
            };

            Button minus = new Button { Text = "-", FontSize = 18, Padding = -10 };
            minus.Clicked += (sender, e) =>
            {
                item.decAmount();
                amountLabel.Text = item.getQuant().ToString();
                // Обновляем отображение если количество стало 0
                if (item.Quantity == 0)
                    selectedBtn_Clicked(sender, e);
            };

            HorizontalStackLayout secondSide = new HorizontalStackLayout() { HorizontalOptions = LayoutOptions.Center };
            secondSide.Children.Add(minus);
            secondSide.Children.Add(amountLabel);

            Button plus = new Button { Text = "+", FontSize = 18, Padding = -10 };
            plus.Clicked += (sender, e) =>
            {
                item.addAmount();
                amountLabel.Text = item.getQuant().ToString();
                // Обновляем отображение
                selectedBtn_Clicked(sender, e);
            };
            secondSide.Children.Add(plus);

            namesSide.Children.Add(firstSide);
            buttonSide.Children.Add(secondSide);

            total += item.Price * item.Quantity;
        }

        // Добавляем итоговую строку
        HorizontalStackLayout totalLayout = new HorizontalStackLayout() { HorizontalOptions = LayoutOptions.CenterAndExpand, Margin = new Thickness(0, 20, 0, 10) };
        totalLayout.Children.Add(new Label
        {
            Text = $"ИТОГО: {total} ₽",
            FontSize = 20,
            FontAttributes = FontAttributes.Bold,
            TextColor = Colors.LightGray,
            VerticalOptions = LayoutOptions.Center
        });

        menuLayout.Children.Add(bothSides);
        menuLayout.Children.Add(totalLayout);
    }
    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        string searchText = e.NewTextValue?.ToLower() ?? "";

        if (string.IsNullOrWhiteSpace(searchText))
        {
            // Если поиск пуст, показываем текущую категорию
            if (currentDisplayMenu != null)
                fetchMenu(currentDisplayMenu);
            return;
        }

        // Собираем все блюда из всех категорий
        var allItems = new List<Item>();
        foreach (var menu in getItems())
            allItems.AddRange(menu);

        // Фильтруем по названию
        var filtered = allItems
            .Where(item => item.Name.ToLower().Contains(searchText))
            .ToList();

        if (filtered.Any())
            fetchMenu(filtered);
        else
        {
            menuLayout.Children.Clear();
            menuLayout.Children.Add(new Label
            {
                Text = "🔍 Ничего не найдено",
                FontSize = 18,
                TextColor = Colors.Gray,
                HorizontalOptions = LayoutOptions.Center,
                Margin = 25
            });
        }
    }
}