import { Component, OnInit } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { MatDialog, MatDialogRef } from '@angular/material/dialog';
import { ToastrService } from 'ngx-toastr';
import { CategoryService } from '../category.service';

@Component({
  selector: 'app-category-add',
  templateUrl: './category-add.component.html',
  styleUrls: ['./category-add.component.scss']
})
export class CategoryAddComponent {
  createForm: any;
  parentCategoryList: any;

  constructor(public dialogRef: MatDialogRef<CategoryAddComponent>,
    private formBuilder: FormBuilder,
    private toastr: ToastrService,
    private categoryService: CategoryService
  ) {

  }

  ngOnInit(): void {
    //Called after the constructor, initializing input properties, and the first call to ngOnChanges.
    //Add 'implements OnInit' to the class.
    this.createForm = this.formBuilder.group({
      name: this.formBuilder.control('', Validators.compose([Validators.required, Validators.minLength(2)])),
      description: this.formBuilder.control('', Validators.maxLength(255)),
      slug: this.formBuilder.control('', Validators.maxLength(255)),
      parentCategoryId: this.formBuilder.control(''),
      cssClass: this.formBuilder.control(''),
    });

    this.getParentCategoryList();
  }

  processCreate(){
    if(this.createForm.valid){
      // const formdata: FormData = new FormData();
      // Object.keys(this.createForm.value).forEach(key => {
      //   formdata.append(key, this.createForm.value[key]);
      // });
      const newCate = {
        categoryName: this.createForm.value["name"],
        categoryDescription: this.createForm.value["description"],
        slug: this.createForm.value["slug"],
        parentCategoryId: this.createForm.value["parentCategoryId"],
        cssClass: this.createForm.value["cssClass"],
      };

      this.categoryService.createCategory(newCate)
        .subscribe({
          next: res => {
            this.toastr.success("Thêm thành công danh mục sản phẩm mới!")
            this.dialogRef.close('success')
          },
          error: err => {
            this.toastr.error("Có lỗi xảy ra trong quá trình tạo mới!")
          }
        });
    }
    else{
      if (this.createForm.get('name').hasError('required')){
        this.toastr.error('Yêu cầu nhập tên danh mục sản phẩm')
      }
      else if(this.createForm.get('description').hasError('maxLength')){
        this.toastr.error('Yêu cầu mô tả danh mục sản phẩm không quá 255 ký tự')
      }
    }
  }

  closePopUp() {
    this.dialogRef.close();
  }

  getParentCategoryList() {
    this.categoryService.getParentCategory().subscribe({
      next: res => {
        this.parentCategoryList = res;
      },
      error: err => {
        this.toastr.error(err);
      }
    });
  }

}
