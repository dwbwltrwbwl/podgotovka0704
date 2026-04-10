using podgotovka0704.ApplicationData;
using podgotovka0704.Helpers;
using podgotovka0704.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace podgotovka0704.Pages
{
    /// <summary>
    /// Логика взаимодействия для DataOutput.xaml
    /// </summary>
    public partial class DataOutput : Page
    {
        private MessageHelpers _mh = new MessageHelpers();
        public DataOutput()
        {
            InitializeComponent();
            LoadProducts();
            LoadSuppliers();
            SetupUIForRole();
            CBSort.SelectedIndex = 0;
        }
        private void LoadProducts()
        {
            try
            {
                var query = AppConnect.model01.tovary.AsQueryable();
                // фильтрация
                if (CBFiltr.SelectedItem != null && CBFiltr.SelectedItem.ToString() != "Все поставщики")
                {
                    string selectedSuppliers = CBFiltr.SelectedItem.ToString();
                    query = query.Where(t => t.suppliers.supplier_name == selectedSuppliers);
                }
                // поиск
                if (!string.IsNullOrWhiteSpace(TBSearch.Text))
                {
                    string searchText = TBSearch.Text.ToLower();
                    query = query.Where(t => t.naimenovanies.naimenovanie.ToLower().Contains(searchText) || 
                                        t.description.ToLower().Contains(searchText));
                }
                // сортировка
                if (CBSort.SelectedIndex > 0)
                {
                    switch(CBSort.SelectedIndex)
                    {
                        case 1:
                            query = query.OrderBy(t => t.count_sklad);
                            break;
                        case 2:
                            query = query.OrderByDescending(t => t.count_sklad);
                            break;
                    }
                }
                // применение всех фильтров
                var tovaries = query.ToList();
                // преобразование в модель для отображения
                List<TovarViewModel> tovarViewModels = new List<TovarViewModel>();
                foreach (var t in tovaries)
                {
                    tovarViewModels.Add(new TovarViewModel(t));
                }
                // отображение результата
                ProductList.ItemsSource = tovarViewModels;
            }
            catch (Exception ex)
            {
                _mh.ShowError($"Не удалось загруузить товары: {ex.Message}");
                return;
            }
        }
        private void LoadSuppliers()
        {
            try
            {
                CBFiltr.Items.Clear();
                CBFiltr.Items.Add("Все поставщики");
                CBFiltr.SelectedIndex = 0;

                var suppliers = AppConnect.model01.suppliers.ToList();
                foreach (var s in suppliers)
                {
                    CBFiltr.Items.Add(s.supplier_name);
                }
            }
            catch (Exception ex)
            {
                _mh.ShowError($"Ошибка при загрузке поставщиков: {ex.Message}");
                return;
            }
        }
        private void SetupUIForRole()
        {
            int roleId = AppConnect.CurrentRoleId;
            FullUserName.Text = $"Пользователь: {AppConnect.CurrentUser.fio}";

            switch(roleId)
            {
                case 1: // admin
                    // все элементы видны
                    break;
                case 2: // manager
                    ButtonAddTovar.Visibility = Visibility.Collapsed;
                    ButtonDeleteTovar.Visibility = Visibility.Collapsed;
                    break;
                case 3: // user
                    ButtonAddTovar.Visibility = Visibility.Collapsed;
                    ButtonDeleteTovar.Visibility = Visibility.Collapsed;
                    ButtonOrders.Visibility = Visibility.Collapsed;
                    FiltrSortSearch.Visibility = Visibility.Collapsed;
                    break;
                default:
                    ButtonAddTovar.Visibility = Visibility.Collapsed;
                    ButtonDeleteTovar.Visibility = Visibility.Collapsed;
                    ButtonOrders.Visibility = Visibility.Collapsed;
                    FiltrSortSearch.Visibility = Visibility.Collapsed;
                    break;
            }
        }
        private void ApplyFilters()
        {
            LoadProducts();
        }
        private void CBFiltr_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void CBSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void TBSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void ButtonLogOut_Click(object sender, RoutedEventArgs e)
        {
            AppConnect.CurrentUser = null;
            NavigationService.GoBack();
        }

        private void ButtonOrders_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Pages.OrdersPage());
        }

        private void ButtonAddTovar_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Pages.AddEditTovar(null));
        }

        private void ButtonDeleteTovar_Click(object sender, RoutedEventArgs e)
        {
            // проверка
            if (ProductList.SelectedItem == null)
            {
                _mh.ShowError("Выберите товар для удаления!");
                return;
            }
            var selectedTovar = ProductList.SelectedItem as TovarViewModel;
            // проверка на наличие товара в заказах
            try
            {
                var tovarInDb = AppConnect.model01.tovary.FirstOrDefault(t => t.id_tovar == selectedTovar.id_tovar);
                string tovarArticul = tovarInDb.articul;
                if (!string.IsNullOrEmpty(tovarArticul))
                {
                    bool isInOrder = AppConnect.model01.zakazy.Any(z => !string.IsNullOrEmpty(z.articul) && z.articul.Contains(tovarArticul));
                    if (isInOrder)
                    {
                        int ordersCount = AppConnect.model01.zakazy.Count(z => !string.IsNullOrEmpty(z.articul) && z.articul.Contains(tovarArticul));
                        _mh.ShowError($"Товар присутствует в {ordersCount} заказах! Его нельзя удалить");
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                _mh.ShowError($"Ошибка при проверке заказов: {ex.Message}");
                return;
            }
            // удаление товара
            var result = MessageBox.Show($"Вы уверены, что хотите удалить товар '{selectedTovar.naimenovanies.naimenovanie}'?", 
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes)
            {
                return;
            }
            try
            {
                var tovarInDB = AppConnect.model01.tovary.FirstOrDefault(t => t.id_tovar == selectedTovar.id_tovar);
                if (tovarInDB != null)
                {
                    AppConnect.model01.tovary.Remove(tovarInDB);
                    AppConnect.model01.SaveChanges();
                    _mh.ShowInfo("Товар успешно удалён!");
                    LoadProducts();
                }
            }
            catch (Exception ex)
            {
                _mh.ShowError($"Ошибка при удалении товара: {ex.Message}");
            }
        }

        private void ProductList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var selectedViewModel = ProductList.SelectedItem as TovarViewModel;
            var tovarInDb = AppConnect.model01.tovary.FirstOrDefault(t => t.id_tovar == selectedViewModel.id_tovar);
            NavigationService.Navigate(new Pages.AddEditTovar(tovarInDb));
        }
    }
}
