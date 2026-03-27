// <copyright file="CategoryController.cs" ownedby="Dang Vanh">
//  Copyright (c) DangVanh. All rights reserved.
//  FileType: Visual CSharp source file
//  Created On: 29/09/2023
//  Last Modified On: 29/09/2023
//  Description: CategoryController.cs
// </copyright>

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StackExchange.Profiling.Internal;
using StudySystem.Application.Service;
using StudySystem.Application.Service.Interfaces;
using StudySystem.Data.Models.Request;
using StudySystem.Data.Models.Response;
using StudySystem.Infrastructure.CommonConstant;
using StudySystem.Infrastructure.Resources;
using StudySystem.Middlewares;

namespace StudySystem.Controllers
{
    //TODO: Fix if there is any problem with the APIs
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ILogger<CategoryController> _logger;
        private readonly IWebHostEnvironment _environment;
        private readonly ICategoryService _categoryService;

        public CategoryController(ILogger<CategoryController> logger, IWebHostEnvironment environment, ICategoryService categoryService)
        {
            _logger = logger;
            _environment = environment;
            _categoryService = categoryService;
        }

        /// <summary>
        /// GetCategoryById
        /// </summary>
        /// <returns></returns>
        [HttpGet(Router.GetAllCategory)]
        public async Task<ActionResult<StudySystemAPIResponse<ListCategoryResponseModel>>> GetAllCategory()
        {
            var rs = await _categoryService.GetAllCategoryDetails();

            return new StudySystemAPIResponse<ListCategoryResponseModel>(StatusCodes.Status200OK, new Response<ListCategoryResponseModel>(true, rs));
        }

        /// <summary>
        /// GetCategoryById
        /// </summary>
        /// <param name="categoryId"></param>
        /// <returns></returns>
        [HttpGet(Router.GetCategoryById)]
        public async Task<ActionResult<StudySystemAPIResponse<CategoryResponseModel>>> GetCategoryById(string categoryId)
        {
            var rs = await _categoryService.GetCategoryDetailById(categoryId);

            return new StudySystemAPIResponse<CategoryResponseModel>(StatusCodes.Status200OK, new Response<CategoryResponseModel>(true, rs));
        }

        /// <summary>
        /// CreateCategory
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="BadHttpRequestException"></exception>
        /// <exception cref="HttpRequestException"></exception>
        [HttpPost(Router.CreateCategory)]
        [Authorize]
        [AuthPermission]
        public async Task<ActionResult<StudySystemAPIResponse<object>>> CreateCategory([FromBody] CreateCategoryRequestModel request)
        {
            try
            {
                var rs = await _categoryService.CreateCategory(request);
                if (rs.IsNullOrWhiteSpace() || rs.Contains("Tạo mới thất bại"))
                {
                    throw new BadHttpRequestException(Message.ErrorCreateCategory);
                }
                return new StudySystemAPIResponse<object>(StatusCodes.Status200OK, new Response<object>(true, rs));
            }
            catch(Exception ex)
            {
                _logger.LogError($"Create category: {ex.Message}");
                throw new HttpRequestException(ex.Message, ex.InnerException, System.Net.HttpStatusCode.InternalServerError);
            }
        }

        /// <summary>
        /// Gets the parent categories.
        /// </summary>
        /// <returns></returns>
        /// <exception cref="HttpRequestException"></exception>
        [HttpGet(Router.GetParentCategoryList)]
        public async Task<ActionResult<StudySystemAPIResponse<ListCategoryResponseModel>>> GetParentCategories()
        {
            try
            {
                var rs = await _categoryService.GetAllParentCategoryDetails();
                if (rs == null || rs.CategoryResponseList == null || rs.CategoryResponseList.Count == 0)
                {
                    return new StudySystemAPIResponse<ListCategoryResponseModel>(StatusCodes.Status204NoContent, new Response<ListCategoryResponseModel>(false, rs));
                }
                return new StudySystemAPIResponse<ListCategoryResponseModel>(StatusCodes.Status200OK, new Response<ListCategoryResponseModel>(true, rs));
            }
            catch(Exception ex)
            {
                _logger.LogError($"Create category: {ex.Message}");
                throw new HttpRequestException(ex.Message, ex.InnerException, System.Net.HttpStatusCode.InternalServerError);
            }
        }

        /// <summary>
        /// Gets the children categories.
        /// </summary>
        /// <returns></returns>
        [HttpGet(Router.GetChildrenCategoryList)]
        public async Task<ActionResult<StudySystemAPIResponse<ListCategoryResponseModel>>> GetChildrenCategories()
        {
            try
            {
                var rs = await _categoryService.GetAllChildrenCategoryDetails();
                if (rs?.CategoryResponseList == null || rs.CategoryResponseList.Count == 0)
                {
                    return new StudySystemAPIResponse<ListCategoryResponseModel>(StatusCodes.Status204NoContent, new Response<ListCategoryResponseModel>(false, rs));
                }
                return new StudySystemAPIResponse<ListCategoryResponseModel>(StatusCodes.Status200OK, new Response<ListCategoryResponseModel>(true, rs));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Create category: {ex.Message}");
                throw new HttpRequestException(ex.Message, ex.InnerException, System.Net.HttpStatusCode.InternalServerError);
            }
        }

        /// <summary>
        /// Gets the children category by parent category identifier.
        /// </summary>
        /// <param name="categoryId">The category identifier.</param>
        /// <returns></returns>
        [HttpGet(Router.GetChildrenCategoryListByParentCategoryID)]
        public async Task<ActionResult<StudySystemAPIResponse<ListCategoryResponseModel>>> GetChildrenCategoryByParentCategoryId(string categoryId)
        {
            try
            {
                var rs = await _categoryService.GetAllChildrenCateogryDetailsByParentCategoryId(categoryId);
                if (rs?.CategoryResponseList == null || rs.CategoryResponseList.Count == 0)
                {
                    return new StudySystemAPIResponse<ListCategoryResponseModel>(StatusCodes.Status204NoContent, new Response<ListCategoryResponseModel>(false, rs));
                }
                return new StudySystemAPIResponse<ListCategoryResponseModel>(StatusCodes.Status200OK, new Response<ListCategoryResponseModel>(true, rs));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Create category: {ex.Message}");
                throw new HttpRequestException(ex.Message, ex.InnerException, System.Net.HttpStatusCode.InternalServerError);
            }
        }
    }
}
