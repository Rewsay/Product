using System;
using System.Globalization;

namespace ClassProduct
{
    public class Product
    {
        private string _name;
        private string _manufacturer;
        private decimal _price;
        private DateTime _productionDate;
        private DateTime _expiryDate;

        public Product(string name, string manufacturer, decimal price,
                       DateTime productionDate, DateTime expiryDate)
        {
            Name = name;
            Manufacturer = manufacturer;
            Price = price;
            ProductionDate = productionDate;
            ExpiryDate = expiryDate;
        }

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Наименование не может быть пустым.", nameof(Name));
                _name = value;
            }
        }

        public string Manufacturer
        {
            get => _manufacturer;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Производитель не может быть пустым.", nameof(Manufacturer));
                _manufacturer = value;
            }
        }

        public decimal Price
        {
            get => _price;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Цена должна быть положительным числом.", nameof(Price));
                _price = value;
            }
        }

        public DateTime ProductionDate
        {
            get => _productionDate;
            set
            {
                if (value > DateTime.Today)
                    throw new ArgumentException("Дата производства не может быть в будущем.", nameof(ProductionDate));
                _productionDate = value;
            }
        }

        public DateTime ExpiryDate
        {
            get => _expiryDate;
            set
            {
                if (value <= ProductionDate)
                    throw new ArgumentException("Срок годности должен быть позже даты производства.", nameof(ExpiryDate));
                _expiryDate = value;
            }
        }

        public bool IsExpired => ExpiryDate < DateTime.Today;

        public override string ToString()
        {
            return $"Наименование: {Name}\n" +
                   $"Производитель: {Manufacturer}\n" +
                   $"Цена: {Price:F2} руб.\n" +
                   $"Дата производства: {ProductionDate:dd.MM.yyyy}\n" +
                   $"Срок годности: {ExpiryDate:dd.MM.yyyy}";
        }
    }
}