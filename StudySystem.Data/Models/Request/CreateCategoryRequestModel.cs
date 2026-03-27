using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudySystem.Data.Models.Request
{
    public class CreateCategoryRequestModel
    {
        public string CategoryName { get; set; } = null!;
        public string? CategoryDescription { get; set; }
        public string? Slug { get; set; }
        public string? ParentCategoryId { get; set; }
        public string? CssClass { get; set; }
    }
}
