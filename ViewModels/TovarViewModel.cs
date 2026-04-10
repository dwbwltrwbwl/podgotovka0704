using podgotovka0704.ApplicationData;
using System;
using System.Collections.Generic;
using System.IO.Packaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace podgotovka0704.ViewModels
{
    public class TovarViewModel
    {
        public TovarViewModel(tovary tovary)
        {
            id_tovar = tovary.id_tovar;
            articul = tovary.articul;
            price = tovary.price;
            discount = tovary.discount;
            count_sklad = tovary.count_sklad;
            description = tovary.description;
            image = tovary.image;
            categories = tovary.categories;
            ed_izms = tovary.ed_izms;
            manufacturers = tovary.manufacturers;
            naimenovanies = tovary.naimenovanies;
            suppliers = tovary.suppliers;

            GetBackground();
            GetPrice();
        }
        public string CurrentPhoto
        {
            get {
                if (string.IsNullOrEmpty(image) || string.IsNullOrWhiteSpace(image))
                {
                    return @"\Images\picture.png";
                }
                else
                {
                    return @"\Images\" + image;
                }
            }
        }
        public int id_tovar { get; set; }
        public string articul { get; set; }
        public Nullable<decimal> price { get; set; }
        public Nullable<decimal> oldPrice { get; set; }
        public Nullable<decimal> discount { get; set; }
        public Nullable<int> count_sklad { get; set; }
        public string description { get; set; }
        public string image { get; set; }
        public categories categories { get; set; }
        public ed_izms ed_izms { get; set; }
        public manufacturers manufacturers { get; set; }
        public naimenovanies naimenovanies { get; set; }
        public suppliers suppliers { get; set; }
        public Brush Background { get; set; }
        private void GetBackground()
        {
            //окрас определенных товаров
            if (discount >= 15)
            {
                Background = (Brush)new BrushConverter().ConvertFromString("#2e8b57");
                return;
            }
            else if (count_sklad == 0)
            {
                Background = Brushes.LightBlue;
                return;
            }
            else
            {
                Background = (Brush)new BrushConverter().ConvertFromString("#7fff00");
                return;
            }
        }
        private void GetPrice()
        {
            if (discount == 0)
            {
                return;
            }
            else if (discount > 0)
            {
                oldPrice = price;
                price = oldPrice * (1 - discount / 100);
            }
        }
    }
}
