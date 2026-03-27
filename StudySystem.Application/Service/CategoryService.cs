using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StudySystem.Application.Service.Interfaces;
using StudySystem.Data.EF;
using StudySystem.Data.EF.Repositories;
using StudySystem.Data.EF.Repositories.Interfaces;
using StudySystem.Data.Entites;
using StudySystem.Data.Models.Request;
using StudySystem.Data.Models.Response;
using StudySystem.Infrastructure.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudySystem.Application.Service
{
    public class CategoryService : BaseService, ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CategoryService> _logger;
        private readonly ICategoryRepository _categoryRepository;
        private readonly string _currentUser;

        public CategoryService(IUnitOfWork unitOfWork, ILogger<CategoryService> logger, UserResolverSerive userResolverService) : base(unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            this._categoryRepository = _unitOfWork.CategoryRepository;
            _currentUser = userResolverService.GetUser();
        }

        public async Task<string> CreateCategory(CreateCategoryRequestModel request)
        {
            var excutionStrategy = _unitOfWork.CreateExecutionStrategy();
            var result = false;
            string rs = "";
            await excutionStrategy.Execute(async () =>
            {
                using (var db = await _unitOfWork.BeginTransactionAsync())
                {
                    try
                    {
                        string categoryId = StringUtils.NewGuid();
                        if (await ProcessCreateNewCategory(request, categoryId))
                        {
                            result = true;
                            rs = "Tạo mới thành công";
                            await db.CommitAsync();
                        }
                        if (!result)
                        {
                            rs = "Tạo mới thất bại";
                            await db.RollbackAsync();
                        }
                    }
                    catch (Exception ex)
                    {
                        rs = $"Có lỗi xảy ra: {ex.Message}";
                        _logger.LogError(ex.Message);
                        await db.RollbackAsync();
                        throw new Exception(ex.Message);
                    }

                }
            });

            return rs;
        }

        /// <summary>
        /// ProcessCreateNewProduct
        /// </summary>
        /// <param name="request"></param>
        /// <param name="categoryId"></param>
        /// <returns></returns>
        private async Task<bool> ProcessCreateNewCategory(CreateCategoryRequestModel request, string categoryId)
        {
            if (String.IsNullOrWhiteSpace(request.ParentCategoryId))
            {
                if (await _categoryRepository.FindByAsyn(item => item.CategoryId.ToLower().Equals(request.ParentCategoryId.ToLower())) == null)
                {
                    _logger.LogError("Cant find parent category's guid");
                    return false;
                }
            }
            try
            {
                Category category = new Category
                {
                    CategoryId = StringUtils.CleanTextAdvanced(categoryId),
                    CategoryName = request.CategoryName,
                    CategoryDescription = request.CategoryDescription,
                    CreateUser = _currentUser,
                    UpdateUser = _currentUser,
                    ParentCategoryId = request.ParentCategoryId,
                    Slug = request.Slug,
                    CssClass = request.CssClass,
                };
                await _categoryRepository.CreateCategory(category);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);

            }
            return false;
        }


        //TODO: MAPPING WITH FRONT-END
        public async Task<ListCategoryResponseModel> GetAllCategoryDetails()
        {
            try
            {
                var rs = await _categoryRepository.GetAllCategoryWithParentCategory().ConfigureAwait(false);
                rs = rs.OrderByDescending(item => item.CreateDateAt).ToList();
                var result = new ListCategoryResponseModel();
                foreach(var item in rs)
                {
                    var subCategories = new List<CategoryResponseModel>();
                    CategoryResponseModel newCate = new CategoryResponseModel
                    {
                        CategoryId = item.CategoryId,
                        CategoryName = item.CategoryName == null ? "" : item.CategoryName,
                        CategoryDescription = item.CategoryDescription,
                        ActiveFlag = item.ActiveFlag == true ? "Đang hoạt động" : "Ngưng hoạt động",
                        CreatedDate = item.CreateDateAt.ToString("dd/MM/yyyy hh:mm:ss"),
                        CreatedBy = item.CreateUser,
                        UpdatedDate = item.CreateDateAt.ToString("dd/MM/yyyy hh:mm:ss"),
                        UpdatedBy = item.UpdateUser,
                        Slug = item.Slug,
                    };

                    if (item.SubCategories != null || item.SubCategories.Count > 0)
                    {
                        foreach (var subItem in item.SubCategories)
                        {
                            CategoryResponseModel subCate = new CategoryResponseModel
                            {
                                CategoryId = subItem.CategoryId,
                                CategoryName = subItem.CategoryName,
                                CategoryDescription = subItem.CategoryDescription,
                                ActiveFlag = subItem.ActiveFlag == true ? "Đang hoạt động" : "Ngưng hoạt động",
                                CreatedBy = subItem.CreateUser,
                                CreatedDate = subItem.CreateDateAt.ToString("dd/MM/yyyy hh:mm:ss"),
                                UpdatedBy = subItem.UpdateUser,
                                UpdatedDate = subItem.UpdateDateAt.ToString("dd/MM/yyyy hh:mm:ss"),
                                Slug = subItem.Slug,
                            };
                            subCategories.Add(subCate);
                            newCate.SubCategories = subCategories;
                        }
                    }
                    if (item.ParentCategory != null || item.ParentCategoryId != null)
                    {
                        CategoryResponseModel parentCate = new CategoryResponseModel
                        {
                            CategoryId = item.ParentCategory.CategoryId,
                            CategoryName = item.ParentCategory.CategoryName,
                            CategoryDescription = item.ParentCategory.CategoryDescription,
                            ActiveFlag = item.ParentCategory.ActiveFlag == true ? "Đang hoạt động" : "Ngưng hoạt động",
                            CreatedBy = item.ParentCategory.CreateUser,
                            CreatedDate = item.ParentCategory.CreateDateAt.ToString("dd/MM/yyyy hh:mm:ss"),
                            UpdatedBy = item.ParentCategory.UpdateUser,
                            UpdatedDate = item.ParentCategory.UpdateDateAt.ToString("dd/MM/yyyy hh:mm:ss"),
                            Slug = item.ParentCategory.Slug,

                        };

                        newCate.ParentCategory = parentCate;
                    }
                    result.CategoryResponseList.Add(newCate);
                }
                return result;
            } 
            catch(Exception ex)
            {
                _logger.LogError($"{ex.Message}");
                return null;
            }
        }

        public async Task<CategoryResponseModel> GetCategoryDetailById(string categoryId)
        {
            try
            {
                var rs = await _categoryRepository.GetCategoryById(categoryId);
                return new CategoryResponseModel
                {
                    CategoryId = categoryId,
                    CategoryName = rs.CategoryName,
                    CategoryDescription = rs.CategoryDescription,
                };
            }
            catch(Exception ex)
            {
                _logger.LogError($"{ex.Message}");
                return null;
            }
        }

        public async Task<ListCategoryResponseModel> GetAllChildrenCategoryDetails()
        {
            try
            {
                ListCategoryResponseModel result = new ListCategoryResponseModel();
                var childrenCategoryList = await _categoryRepository.GetAllChildrenCategory();
                foreach(var item in childrenCategoryList)
                {
                    CategoryResponseModel newCategoryResponseModel = new CategoryResponseModel
                    {
                        CategoryId = item.CategoryId,
                        CategoryName = item.CategoryName,
                        CategoryDescription = item.CategoryDescription,
                        ActiveFlag = item.ActiveFlag == true ? "Đang hoạt động" : "Ngưng hoạt động",
                        CreatedBy = item.CreateUser,
                        CreatedDate = item.CreateDateAt.ToString("dd/MM/yyyy hh:mm:ss"), 
                        UpdatedBy = item.UpdateUser,
                        UpdatedDate = item.UpdateDateAt.ToString("dd/MM/yyyy hh:mm:ss"),
                        Slug = item.Slug,
                    };
                    result.CategoryResponseList.Add(newCategoryResponseModel);
                }
                return result;
            }
            catch(Exception ex)
            {
                _logger.LogError($"{ex.Message}");
                return null;

            }
        }

        public async Task<ListCategoryResponseModel> GetAllParentCategoryDetails()
        {
            try
            {
                ListCategoryResponseModel result = new ListCategoryResponseModel();
                var parentCategoryList = await _categoryRepository.GetAllParentCategory();
                foreach (var item in parentCategoryList)
                {
                    CategoryResponseModel newCategoryResponseModel = new CategoryResponseModel
                    {
                        CategoryId = item.CategoryId,
                        CategoryName = item.CategoryName,
                        CategoryDescription = item.CategoryDescription,
                        ActiveFlag = item.ActiveFlag == true ? "Đang hoạt động" : "Ngưng hoạt động",
                        CreatedBy = item.CreateUser,
                        CreatedDate = item.CreateDateAt.ToString("dd/MM/yyyy hh:mm:ss"),
                        UpdatedBy = item.UpdateUser,
                        UpdatedDate = item.UpdateDateAt.ToString("dd/MM/yyyy hh:mm:ss"),
                        Slug = item.Slug,
                    };
                    result.CategoryResponseList.Add(newCategoryResponseModel);
                }
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError($"{ex.Message}");
                return null;

            }
        }

        public async Task<ListCategoryResponseModel> GetAllChildrenCateogryDetailsByParentCategoryId(string parentCategoryId)
        {
            try
            {
                ListCategoryResponseModel result = new ListCategoryResponseModel();
                var childrenCategoryList = await _categoryRepository.GetAllChildreanCategoryByParentCategoryId(parentCategoryId);
                foreach (var item in childrenCategoryList)
                {
                    CategoryResponseModel newCategoryResponseModel = new CategoryResponseModel
                    {
                        CategoryId = item.CategoryId,
                        CategoryName = item.CategoryName,
                        CategoryDescription = item.CategoryDescription,
                        ActiveFlag = item.ActiveFlag == true ? "Đang hoạt động" : "Ngưng hoạt động",
                        CreatedBy = item.CreateUser,
                        CreatedDate = item.CreateDateAt.ToString("dd/MM/yyyy hh:mm:ss"),
                        UpdatedBy = item.UpdateUser,
                        UpdatedDate = item.UpdateDateAt.ToString("dd/MM/yyyy hh:mm:ss"),
                        Slug = item.Slug,
                    };
                    result.CategoryResponseList.Add(newCategoryResponseModel);
                }
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError($"{ex.Message}");
                return null;

            }
        }
    }
}
