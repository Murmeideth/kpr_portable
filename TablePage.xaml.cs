namespace kpr_portable;

public partial class TablePage : ContentPage
{
    OrderObject currentOrder;
    LocalStorage storage;
    TableItem currentTable;

    public TablePage(OrderObject order, LocalStorage storage, TableItem table)
    {
        InitializeComponent();
        this.currentOrder = order;
        this.storage = storage;
        this.currentTable = table;
        infoLabel.Text = $"Стол №{order.tableNum} заказ №{order.orderNum}";
        foreach (OrderItem item in order.items)
        {
            HorizontalStackLayout element = new HorizontalStackLayout() { HorizontalOptions = LayoutOptions.Center };
            Label nameLabel = new Label
            {
                Text = item.getName(),
                FontSize = 18,
                TextColor = Colors.Gainsboro,
                Margin = 5,
                VerticalOptions = LayoutOptions.Center
            };
            Label amountLabel = new Label
            {
                Text = $"{item.Price} x {item.Quantity}",
                FontSize = 18,
                TextColor = Colors.Gainsboro,
                Margin = 5,
                VerticalOptions = LayoutOptions.Center
            };
            CheckBox isDone = new CheckBox
            {
                IsChecked = item.doneItem,
                VerticalOptions = LayoutOptions.Center
            };
            isDone.CheckedChanged += (sender, e) =>
            {
                item.checkDone();
                (sender as CheckBox).IsChecked = item.doneItem;
                if (item.doneItem)
                {
                    nameLabel.TextDecorations = TextDecorations.Strikethrough;
                    amountLabel.TextDecorations = TextDecorations.Strikethrough;
                }
                else
                {
                    nameLabel.TextDecorations = TextDecorations.None;
                    amountLabel.TextDecorations = TextDecorations.None;
                }
                order.getCheck();
                SaveOrder();
            };
            if (isDone.IsChecked)
            {
                nameLabel.TextDecorations = TextDecorations.Strikethrough;
                amountLabel.TextDecorations = TextDecorations.Strikethrough;
            }
            element.Children.Add(isDone);
            element.Children.Add(nameLabel);
            element.Children.Add(amountLabel);
            orderLayout.Children.Add(element);
        }
    }

    private void SaveOrder()
    {
        // Обновляем заказ в таблице
        var orderIndex = currentTable.orders.FindIndex(o => o.orderNum == currentOrder.orderNum);
        if (orderIndex != -1)
        {
            currentTable.orders[orderIndex] = currentOrder;
            storage.SaveFile(currentTable);
        }
    }

    private async void backBtn_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }

    private async void deleteBtn_Clicked(object sender, EventArgs e)
    {
        if (await DisplayAlert("Внимание", "Точно удаляем заказ?", "Да", "Нет"))
        {
            currentTable.orders.Remove(currentOrder);
            storage.SaveFile(currentTable);
            await Navigation.PopModalAsync();
        }
    }

    // В TablePage
    private async void updateBtn_Clicked(object sender, EventArgs e)
    {
        var editPage = new NewPage1(currentTable, storage, currentOrder);
        editPage.Disappearing += (s, ev) =>
        {
            // Просто обновляем отображение, заказ уже сохранен в NewPage1
            RefreshOrderDisplay(currentOrder);
        };
        await Navigation.PushModalAsync(editPage);
    }
    private void RefreshOrderDisplay(OrderObject order)
    {
        // Очищаем старый интерфейс
        orderLayout.Children.Clear();

        // Обновляем текущий заказ
        currentOrder = order;

        // Пересоздаем элементы для каждого блюда
        foreach (OrderItem item in order.items)
        {
            HorizontalStackLayout element = new HorizontalStackLayout() { HorizontalOptions = LayoutOptions.Center };

            Label nameLabel = new Label
            {
                Text = item.getName(),
                FontSize = 18,
                TextColor = Colors.Gainsboro,
                Margin = 5,
                VerticalOptions = LayoutOptions.Center
            };

            Label amountLabel = new Label
            {
                Text = $"{item.Price} x {item.Quantity}",
                FontSize = 18,
                TextColor = Colors.Gainsboro,
                Margin = 5,
                VerticalOptions = LayoutOptions.Center
            };

            CheckBox isDone = new CheckBox
            {
                IsChecked = item.doneItem,
                VerticalOptions = LayoutOptions.Center
            };

            // Применяем зачеркивание если выполнено
            if (item.doneItem)
            {
                nameLabel.TextDecorations = TextDecorations.Strikethrough;
                amountLabel.TextDecorations = TextDecorations.Strikethrough;
            }

            // Подписываемся на событие изменения чекбокса
            isDone.CheckedChanged += (sender, e) =>
            {
                item.checkDone();
                (sender as CheckBox).IsChecked = item.doneItem;

                if (item.doneItem)
                {
                    nameLabel.TextDecorations = TextDecorations.Strikethrough;
                    amountLabel.TextDecorations = TextDecorations.Strikethrough;
                }
                else
                {
                    nameLabel.TextDecorations = TextDecorations.None;
                    amountLabel.TextDecorations = TextDecorations.None;
                }

                order.getCheck();
                SaveOrder();
            };

            element.Children.Add(isDone);
            element.Children.Add(nameLabel);
            element.Children.Add(amountLabel);
            orderLayout.Children.Add(element);
        }
    }
}    
