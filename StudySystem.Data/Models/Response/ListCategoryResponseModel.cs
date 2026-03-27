using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudySystem.Data.Models.Response
{
    public class ListCategoryResponseModel
    {
        public List<CategoryResponseModel> CategoryResponseList { get; set; } = new List<CategoryResponseModel>();
    }

    public class CategoryResponseModel
    {
        [Required]
        public string CategoryId { get; set; } = null!;

        [Required]
        public string CategoryName { get; set; } = null!;

        public string? Slug { get; set; }

        public string? CssClass { get; set; }

        public string? CategoryDescription { get; set; }

        public string? ActiveFlag { get; set; }

        public string CreatedDate { get; set; } = null!;

        public string CreatedBy { get; set; } = null!;

        public string UpdatedDate { get; set; } = null!;

        public string UpdatedBy { get; set; } = null!;

        public List<CategoryResponseModel>? SubCategories { get; set; }

        public CategoryResponseModel ParentCategory { get; set; }
    }

}
