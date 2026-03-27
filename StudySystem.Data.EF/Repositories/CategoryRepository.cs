using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StudySystem.Data.EF.Repositories.Interfaces;
using StudySystem.Data.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudySystem.Data.EF.Repositories
{
    public class CategoryRepository : Repository<Category>, ICategoryRepository
    {
        private readonly AppDbContext _context;

        public CategoryRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task CreateCategory(Category category)
        {
            await _context.Categories.AddAsync(category).ConfigureAwait(false);
            await _context.SaveChangesAsync().ConfigureAwait(false);
        }

        public async Task<List<Category>> GetAllCategory()
        {
            List<Category> categoryList =  await _context.Categories.ToListAsync().ConfigureAwait(false);
            if(categoryList != null)
            {
                foreach(var category in categoryList)
                {
                    List<Category> subCategoryList = await _context.Categories.Where(item => !string.IsNullOrWhiteSpace(item.ParentCategoryId) && item.ParentCategoryId == category.CategoryId).ToListAsync();
                    category.SubCategories = subCategoryList;
                }
            }

            return categoryList;
        }

        public async Task<List<Category>> GetAllCategoryWithParentCategory()
        {
            List<Category> categoryList = await _context.Categories.ToListAsync().ConfigureAwait(false);
            if (categoryList != null)
            {
                foreach (var category in categoryList)
                {
                    List<Category> subCategoryList = await _context.Categories.Where(item => !string.IsNullOrWhiteSpace(item.ParentCategoryId) && item.ParentCategoryId == category.CategoryId).ToListAsync();
                    category.SubCategories = subCategoryList;
                }
            }

            return categoryList;
        }

        public async Task<List<Category>> GetAllChildreanCategoryByParentCategoryId(string parentCategoryId)
        {
            return await _context.Categories.Where(category => !string.IsNullOrWhiteSpace(category.ParentCategoryId) && category.ParentCategoryId.Equals(parentCategoryId)).ToListAsync().ConfigureAwait(false);
        }

        public async Task<List<Category>> GetAllChildrenCategory()
        {
            return await _context.Categories.Where(category => !string.IsNullOrWhiteSpace(category.ParentCategoryId)).ToListAsync().ConfigureAwait(false);
        }

        public async Task<List<Category>> GetAllParentCategory()
        {
            return await _context.Categories.Where(category => string.IsNullOrWhiteSpace(category.ParentCategoryId)).ToListAsync().ConfigureAwait(false);
        }

        public async Task<Category?> GetCategoryById(string id)
        {
            var category = await _context.Categories.FirstOrDefaultAsync(c => c.CategoryId.Equals(id)).ConfigureAwait(false);
            if(category != null)
            {
                List<Category> subCategoryList = await _context.Categories.Where(item => !string.IsNullOrWhiteSpace(item.ParentCategoryId) && item.ParentCategoryId.Trim().ToLower() == category.CategoryId.Trim().ToLower()).ToListAsync();
                category.SubCategories = subCategoryList;
            }
            return category;
        }

        public async Task<bool> HardDeleteCategory(string id)
        {
            var rs = await _context.Set<Category>().SingleOrDefaultAsync(x => x.CategoryId.Equals(id)).ConfigureAwait(false);
            if (rs != null)
            {
                _context.Remove(rs);
                await _context.SaveChangesAsync().ConfigureAwait(false);
                return true;
            }
            return false;
        }

        public async Task<bool> IsCategoryExist(string id)
        {
            return await _context.Categories.AnyAsync(x => x.CategoryId.Equals(id));
        }

        public async Task<bool> IsCategoryNameExist(string name)
        {
            return await _context.Categories.AnyAsync(x => x.CategoryName != null && x.CategoryName.ToLower().Trim().Equals(name.ToLower().Trim())).ConfigureAwait(false);
        }

        public async Task<bool> SoftDeleteCategory(string id)
        {
            var rs = await _context.Set<Category>().SingleOrDefaultAsync(x => x.CategoryId.Equals(id)).ConfigureAwait(false);
            if(rs != null)
            {
                rs.ActiveFlag = false;
                _context.Update(rs);
                await _context.SaveChangesAsync().ConfigureAwait(false);
                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<bool> UpdateCategory(Category category)
        {
            var rs = await _context.Set<Category>().SingleOrDefaultAsync(x => x.CategoryId.Equals(category.CategoryId)).ConfigureAwait(false);
            if(rs != null)
            {
                rs.CategoryName = category.CategoryName;
                rs.CategoryDescription = category.CategoryDescription;
                _context.Update(rs);
                await _context.SaveChangesAsync().ConfigureAwait(false);
                return true;
            }
            return false;
        }
    }
}
