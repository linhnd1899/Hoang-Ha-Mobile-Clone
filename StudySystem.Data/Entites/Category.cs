using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudySystem.Data.Entites
{
    public class Category : BaseEntity
    {
        [Key]
        public string CategoryId { get; set; } = null!;
        public string? CategoryName { get; set; }
        public string? CategoryDescription { get; set; }
        public string? Slug { get; set; }
        public string? CssClass { get; set; }
        public string? ParentCategoryId { get; set; }
        public Category? ParentCategory { get; set; }
        public List<Category>? SubCategories { get; set; }
        public List<ProductCategory>? ProductCategories { get; set; }

    }
}
