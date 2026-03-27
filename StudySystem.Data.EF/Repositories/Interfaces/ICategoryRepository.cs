using StudySystem.Data.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudySystem.Data.EF.Repositories.Interfaces
{
    public interface ICategoryRepository : IRepository<Category>
    {
        Task CreateCategory(Category category);

        Task<List<Category>> GetAllCategory();

        Task<List<Category>> GetAllCategoryWithParentCategory();

        Task<List<Category>> GetAllParentCategory();

        Task<List<Category>> GetAllChildrenCategory();

        Task<List<Category>> GetAllChildreanCategoryByParentCategoryId(string parentCategoryId);

        Task<bool> SoftDeleteCategory(string id);

        Task<bool> UpdateCategory(Category category);

        Task<bool> HardDeleteCategory(string id);

        Task<bool> IsCategoryExist(string id);

        Task<bool> IsCategoryNameExist(string name);

        Task<Category?> GetCategoryById(string id);

    }
}
