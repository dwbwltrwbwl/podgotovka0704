using podgotovka0704.ApplicationData;
using podgotovka0704.Helpers;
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
    /// Логика взаимодействия для AddEditTovar.xaml
    /// </summary>
    public partial class AddEditTovar : Page
    {
        private MessageHelpers _mh = new MessageHelpers();
        public tovary tovary1 = new tovary();
        public AddEditTovar(tovary tovary)
        {
            InitializeComponent();

            if (tovary != null)
            {
                tovary1 = tovary;
            }

            DataContext = tovary1;

            if (tovary != null)
            {
                SelectComboBoxValues();
            }

            LoadComboboxes();
        }
        private void SelectComboBoxValues()
        {
            // устанавливаем выбранные значения в CB
            if (tovary1.naimenovanies != null)
            {
                CBName.SelectedItem = tovary1.naimenovanies.naimenovanie;
            }
            if (tovary1.ed_izms != null)
            {
                CBUnit.SelectedItem = tovary1.ed_izms.ed_izm_name;
            }
            if (tovary1.categories != null)
            {
                CBCategory.SelectedItem = tovary1.categories.category_name;
            }
            if (tovary1.manufacturers != null)
            {
                CBManufacturer.SelectedItem = tovary1.manufacturers.manufacturer_name;
            }
            if (tovary1.suppliers != null)
            {
                CBSupplier.SelectedItem = tovary1.suppliers.supplier_name;
            }
            // устанавливаем выбранные значения в TB
            TBArticul.Text = tovary1.articul;
            TBDescription.Text = tovary1.description;
            TBCountSklad.Text = tovary1.count_sklad?.ToString();
            TBPrice.Text = tovary1.price?.ToString();
            TBDiscount.Text = tovary1.discount?.ToString();
        }
        private void LoadComboboxes()
        {
            // загрузка наименований
            var names = AppConnect.model01.naimenovanies.ToList();
            foreach (var n in names)
            {
                CBName.Items.Add(n.naimenovanie);
            }
            // загрузка единиц измерений
            var units = AppConnect.model01.ed_izms.ToList();
            foreach (var u in units)
            {
                CBUnit.Items.Add(u.ed_izm_name);
            }
            // загрузка поставщиков
            var suppliers = AppConnect.model01.suppliers.ToList();
            foreach (var s in suppliers)
            {
                CBSupplier.Items.Add(s.supplier_name);
            }
            // загрузка производителей
            var manufacturers = AppConnect.model01.manufacturers.ToList();
            foreach (var m in manufacturers)
            {
                CBManufacturer.Items.Add(m.manufacturer_name);
            }
            // загрузка категорий
            var categories = AppConnect.model01.categories.ToList();
            foreach (var c in categories)
            {
                CBCategory.Items.Add(c.category_name);
            }
        }
        private void ButtonLogOut_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void ButtonSave_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput())
            {
                return;
            }

            try
            {
                // Заполняем объект tovary1 данными из полей
                tovary1.articul = TBArticul.Text;
                tovary1.description = TBDescription.Text;
                tovary1.count_sklad = int.Parse(TBCountSklad.Text);
                tovary1.price = decimal.Parse(TBPrice.Text);
                tovary1.discount = decimal.Parse(TBDiscount.Text); // В БД decimal, а не int

                // Получаем ID выбранных значений из ComboBox
                if (CBName.SelectedItem != null)
                {
                    string selectedName = CBName.SelectedItem.ToString();
                    var naimenovanie = AppConnect.model01.naimenovanies
                        .FirstOrDefault(n => n.naimenovanie == selectedName);
                    if (naimenovanie != null)
                    {
                        tovary1.id_naimenovanie = naimenovanie.id_naimenovanie;
                        tovary1.naimenovanies = naimenovanie;
                    }
                }

                if (CBUnit.SelectedItem != null)
                {
                    string selectedUnit = CBUnit.SelectedItem.ToString();
                    var edIzm = AppConnect.model01.ed_izms
                        .FirstOrDefault(u => u.ed_izm_name == selectedUnit);
                    if (edIzm != null)
                    {
                        tovary1.id_ed_izm = edIzm.id_ed_izm;
                        tovary1.ed_izms = edIzm;
                    }
                }

                if (CBCategory.SelectedItem != null)
                {
                    string selectedCategory = CBCategory.SelectedItem.ToString();
                    var category = AppConnect.model01.categories
                        .FirstOrDefault(c => c.category_name == selectedCategory);
                    if (category != null)
                    {
                        tovary1.id_category = category.id_category;
                        tovary1.categories = category;
                    }
                }

                if (CBManufacturer.SelectedItem != null)
                {
                    string selectedManufacturer = CBManufacturer.SelectedItem.ToString();
                    var manufacturer = AppConnect.model01.manufacturers
                        .FirstOrDefault(m => m.manufacturer_name == selectedManufacturer);
                    if (manufacturer != null)
                    {
                        tovary1.id_manufacturer = manufacturer.id_manufacturer;
                        tovary1.manufacturers = manufacturer;
                    }
                }

                if (CBSupplier.SelectedItem != null)
                {
                    string selectedSupplier = CBSupplier.SelectedItem.ToString();
                    var supplier = AppConnect.model01.suppliers
                        .FirstOrDefault(s => s.supplier_name == selectedSupplier);
                    if (supplier != null)
                    {
                        tovary1.id_supplier = supplier.id_supplier;
                        tovary1.suppliers = supplier;
                    }
                }

                // Проверяем, новый ли это товар (id_tovar == 0)
                if (tovary1.id_tovar == 0)
                {
                    // Генерируем новый ID, так как в таблице нет IDENTITY
                    int maxId = AppConnect.model01.tovary.Max(t => (int?)t.id_tovar) ?? 0;
                    tovary1.id_tovar = maxId + 1;

                    // Добавляем новый товар
                    AppConnect.model01.tovary.Add(tovary1);
                }
                else
                {
                    // Для существующего товара находим его в контексте и обновляем
                    var existingTovar = AppConnect.model01.tovary
                        .FirstOrDefault(t => t.id_tovar == tovary1.id_tovar);

                    if (existingTovar != null)
                    {
                        // Обновляем все поля
                        existingTovar.articul = tovary1.articul;
                        existingTovar.description = tovary1.description;
                        existingTovar.count_sklad = tovary1.count_sklad;
                        existingTovar.price = tovary1.price;
                        existingTovar.discount = tovary1.discount;
                        existingTovar.id_naimenovanie = tovary1.id_naimenovanie;
                        existingTovar.id_ed_izm = tovary1.id_ed_izm;
                        existingTovar.id_category = tovary1.id_category;
                        existingTovar.id_manufacturer = tovary1.id_manufacturer;
                        existingTovar.id_supplier = tovary1.id_supplier;
                    }
                }

                // Сохраняем изменения в БД
                AppConnect.model01.SaveChanges();

                _mh.ShowInfo("Данные успешно сохранены!");

                // Возвращаемся на предыдущую страницу
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                // Выводим подробную информацию об ошибке
                string errorMessage = ex.Message;

                if (ex.InnerException != null)
                {
                    errorMessage += "\n\nInner Exception: " + ex.InnerException.Message;

                    if (ex.InnerException.InnerException != null)
                    {
                        errorMessage += "\n\nInner Inner Exception: " + ex.InnerException.InnerException.Message;
                    }
                }

                _mh.ShowError($"Ошибка при сохранении данных:\n{errorMessage}");
            }
        }
        private bool ValidateInput()
        {
            StringBuilder errors = new StringBuilder();

            string articul = TBArticul.Text;
            string price = TBPrice.Text;
            string discount = TBDiscount.Text;
            string countSklad = TBCountSklad.Text;
            string description = TBDescription.Text;

            if (string.IsNullOrWhiteSpace(articul))
            {
                errors.AppendLine("Поле артикул не заполнено!");
            }
            if (string.IsNullOrWhiteSpace(price) || !decimal.TryParse(price, out decimal priceVal) || priceVal < 0)
            {
                errors.AppendLine("Поле цена не заполнено или содержит некорректное значение!");
            }
            if (string.IsNullOrWhiteSpace(discount) || !decimal.TryParse(discount, out decimal discountVal) || discountVal > 100 || discountVal < 0)
            {
                errors.AppendLine("Поле скидка не заполнено или содержит некорректное значение (должно быть от 0 до 100)!");
            }
            if (string.IsNullOrWhiteSpace(countSklad) || !int.TryParse(countSklad, out int countSkladVal) || countSkladVal < 0)
            {
                errors.AppendLine("Поле кол-во на складе не заполнено или содержит некорректное значение!");
            }
            if (string.IsNullOrWhiteSpace(description))
            {
                errors.AppendLine("Поле описание не заполнено!");
            }

            // Проверка выбора значений в ComboBox
            if (CBName.SelectedItem == null)
            {
                errors.AppendLine("Не выбрано наименование товара!");
            }
            if (CBUnit.SelectedItem == null)
            {
                errors.AppendLine("Не выбрана единица измерения!");
            }
            if (CBCategory.SelectedItem == null)
            {
                errors.AppendLine("Не выбрана категория!");
            }
            if (CBManufacturer.SelectedItem == null)
            {
                errors.AppendLine("Не выбран производитель!");
            }
            if (CBSupplier.SelectedItem == null)
            {
                errors.AppendLine("Не выбран поставщик!");
            }

            if (errors.Length > 0)
            {
                _mh.ShowError(errors.ToString());
                return false;
            }
            return true;
        }
    }
}
