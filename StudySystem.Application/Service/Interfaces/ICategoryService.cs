using StudySystem.Data.Models.Request;
using StudySystem.Data.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudySystem.Application.Service.Interfaces
{
    public interface ICategoryService : IBaseService
    {

        /// <summary>
        /// CreateCategory
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<string> CreateCategory(CreateCategoryRequestModel request);

        /// <summary>
        /// GetAllCategoryDetails
        /// </summary>
        /// <returns></returns>
        Task<ListCategoryResponseModel> GetAllCategoryDetails();

        /// <summary>
        /// Gets all children category details.
        /// </summary>
        /// <returns></returns>
        Task<ListCategoryResponseModel> GetAllChildrenCategoryDetails();

        /// <summary>
        /// Gets all parent category details.
        /// </summary>
        /// <returns></returns>
        Task<ListCategoryResponseModel> GetAllParentCategoryDetails();

        /// <summary>
        /// Gets all children cateogry details by parent category identifier.
        /// </summary>
        /// <param name="parentCategoryId">The parent category identifier.</param>
        /// <returns></returns>
        Task<ListCategoryResponseModel> GetAllChildrenCateogryDetailsByParentCategoryId(string parentCategoryId);

        /// <summary>
        /// GetCategoryDetailById
        /// </summary>
        /// <param name="categoryId">The category identifier.</param>
        /// <returns></returns>
        Task<CategoryResponseModel> GetCategoryDetailById(string categoryId);
    }
}
