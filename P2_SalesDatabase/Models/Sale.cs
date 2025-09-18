using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace P02_SalesDatabase.Models
{
    public class Sale
    {
        public int SaleId { get; set; }

        public DateTime Date { get; set; }

        // Foreign Keys
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public int CustomerId { get; set; }
        public Customer Customer { get; set; } = null!;

        public int StoreId { get; set; }
        public Store Store { get; set; } = null!;
    }
}
