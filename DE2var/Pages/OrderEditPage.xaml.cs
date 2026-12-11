using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DE2var.Models;
using static DE2var.Pages.Orders;

namespace DE2var.Pages
{
    public partial class OrderEditPage : Page
    {
        private long _orderId;                        
        private bool _isEdit;

        public class OrderItemRow
        {
            public long ProductId { get; set; }
            public string ProductName { get; set; }
            public long Amount { get; set; }
        }

        private readonly List<OrderItemRow> _items = new List<OrderItemRow>();

        public OrderEditPage() : this(null) { }

        public OrderEditPage(OrderData orderData)
        {
            InitializeComponent();

            if (orderData == null)
            {
                _isEdit = false;
                _orderId = 0;
                LoadDictionaries();
                OrdersGrid.ItemsSource = _items;
                return;
            }

            _isEdit = true;
            _orderId = orderData.Id;
            LoadDictionaries();
            LoadExisting(orderData.Id);
            OrdersGrid.ItemsSource = _items;
        }

        private void LoadDictionaries()
        {
            using (var context = new BicyclesContext())
            {
                ProductBox.ItemsSource = context.Products
                    .Select(p => new { p.Id, p.Name })
                    .ToList();
                ProductBox.DisplayMemberPath = "Name";
                ProductBox.SelectedValuePath = "Id";

                StatusBox.ItemsSource = context.Statuses.Select(c => c.Name).ToList();
                PickupBox.ItemsSource = context.PickupPoints.Select(c => c.Address).ToList();
            }
        }

        private void LoadExisting(long id)
        {
            using (var context = new BicyclesContext())
            {
                var order = context.Orders.FirstOrDefault(o => o.Id == id);
                if (order == null)
                {
                    MessageBox.Show("Заказ не найден.");
                    _isEdit = false;
                    return;
                }

                CodeBox.Text = order.Code;
                OrderBox.SelectedDate = order.DateOfOrdering.ToDateTime(TimeOnly.MinValue);
                DeliveryBox.SelectedDate = order.DateOfDelivery.ToDateTime(TimeOnly.MinValue);
                NameBox.Text = order.Name;
                SurnameBox.Text = order.Surname;
                MiddleNameBox.Text = order.MiddleName;

                var status = context.Statuses.FirstOrDefault(s => s.Id == order.StatusId);
                if (status != null) StatusBox.SelectedItem = status.Name;

                var pickup = context.PickupPoints.FirstOrDefault(p => p.Id == order.PickupPointId);
                if (pickup != null) PickupBox.SelectedItem = pickup.Address;

                var products = context.Products.ToList();
                foreach (var oc in context.OrderContents.Where(x => x.OrderId == order.Id))
                {
                    var p = products.FirstOrDefault(x => x.Id == oc.ProductId);
                    _items.Add(new OrderItemRow
                    {
                        ProductId = oc.ProductId,
                        ProductName = p?.Name ?? "(удалён)",
                        Amount = oc.Amount
                    });
                }
            }
        }

        private void DeleteContentBtn_Click(object sender, RoutedEventArgs e)
        {
            var selected = OrdersGrid.SelectedItem as OrderItemRow;
            if (selected == null)
            {
                MessageBox.Show("Выберите строку для удаления!");
                return;
            }
            _items.Remove(selected);
            RefreshGrid();
        }

        private void AddContentBtn_Click(object sender, RoutedEventArgs e)
        {
            if (ProductBox.SelectedValue == null)                    
            {
                MessageBox.Show("Выберите товар!");
                return;
            }

            if (!long.TryParse(AmountBox.Text, out long amount) || amount <= 0)
            {
                MessageBox.Show("Введите корректное количество!");
                return;
            }

            long productId = (long)ProductBox.SelectedValue;
            string productName = ProductBox.Text;

            var existing = _items.FirstOrDefault(i => i.ProductId == productId);
            if (existing != null) existing.Amount += amount;
            else _items.Add(new OrderItemRow
            {
                ProductId = productId,
                ProductName = productName,
                Amount = amount
            });

            RefreshGrid();
            AmountBox.Clear();
        }

        private void RefreshGrid()
        {
            OrdersGrid.ItemsSource = null;
            OrdersGrid.ItemsSource = _items;
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            if (!_isEdit)
            {
                MessageBox.Show("Невозможно удалить несуществующий заказ!");
                return;
            }

            if (MessageBox.Show("Удалить заказ?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                return;

            using (var context = new BicyclesContext())
            using (var tx = context.Database.BeginTransaction())
            {
                try
                {
                    context.OrderContents.RemoveRange(
                        context.OrderContents.Where(x => x.OrderId == _orderId));

                    var order = context.Orders.FirstOrDefault(o => o.Id == _orderId);
                    if (order != null) context.Orders.Remove(order);

                    context.SaveChanges();
                    tx.Commit();
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    MessageBox.Show("Ошибка удаления: " + ex.Message);
                    return;
                }
            }

            NavigateBack();
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigateBack();
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(CodeBox.Text) ||
                StatusBox.SelectedItem == null ||
                PickupBox.SelectedItem == null ||
                OrderBox.SelectedDate == null ||
                DeliveryBox.SelectedDate == null ||
                string.IsNullOrWhiteSpace(SurnameBox.Text) ||
                string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Заполните все обязательные поля!");
                return;
            }

            if (OrderBox.SelectedDate > DeliveryBox.SelectedDate)
            {
                MessageBox.Show("Дата выдачи не может быть раньше даты заказа!");
                return;
            }

            using (var context = new BicyclesContext())
            using (var tx = context.Database.BeginTransaction())     
            {
                try
                {
                    Order orderEntity = _isEdit
                        ? context.Orders.FirstOrDefault(o => o.Id == _orderId)
                        : new Order();

                    if (orderEntity == null)
                    {
                        MessageBox.Show("Заказ не найден!");
                        return;
                    }

                    var status = context.Statuses
                        .FirstOrDefault(s => s.Name == (string)StatusBox.SelectedItem);
                    var pickup = context.PickupPoints
                        .FirstOrDefault(p => p.Address == (string)PickupBox.SelectedItem);

                    if (status == null || pickup == null)           
                    {
                        MessageBox.Show("Не удалось найти статус или пункт выдачи.");
                        return;
                    }

                    orderEntity.Code = CodeBox.Text;
                    orderEntity.DateOfOrdering = DateOnly.FromDateTime(OrderBox.SelectedDate.Value);
                    orderEntity.DateOfDelivery = DateOnly.FromDateTime(DeliveryBox.SelectedDate.Value);
                    orderEntity.Name = NameBox.Text.Trim();
                    orderEntity.Surname = SurnameBox.Text.Trim();
                    orderEntity.MiddleName = string.IsNullOrWhiteSpace(MiddleNameBox.Text)
                        ? null
                        : MiddleNameBox.Text.Trim();
                    orderEntity.StatusId = status.Id;
                    orderEntity.PickupPointId = pickup.Id;

                    if (!_isEdit) context.Orders.Add(orderEntity);
                    context.SaveChanges();

                    if (_isEdit)
                        context.OrderContents.RemoveRange(
                            context.OrderContents.Where(x => x.OrderId == orderEntity.Id));

                    foreach (var row in _items)
                        context.OrderContents.Add(new OrderContent
                        {
                            OrderId = orderEntity.Id,
                            ProductId = row.ProductId,
                            Amount = row.Amount
                        });

                    context.SaveChanges();
                    tx.Commit();
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    MessageBox.Show("Ошибка сохранения: " + ex.Message);
                }
            }

            NavigateBack();
        }

        private void NavigateBack()
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;
            mainWindow.TitleBlock.Text = "Orders";
            mainWindow.MainFrame.Navigate(new Orders());
        }
    }
}