import { Component } from '@angular/core';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { CategoryService } from '../category.service';
import { Subscription } from 'rxjs';
import { CategoryUpdateComponent } from '../category-update/category-update.component';
import { CategoryAddComponent } from '../category-add/category-add.component';

@Component({
  selector: 'app-category-list',
  templateUrl: './category-list.component.html',
  styleUrls: ['./category-list.component.scss']
})
export class CategoryListComponent {

  constructor(private dialog: MatDialog, private service: CategoryService) {
  }
  //#region  fillter
  textFillter: any;
  allObject: any;
  filterResults() {
    if (!this.textFillter) {
      this.allObject = this.POSTS;
      return;
    }
    this.allObject = this.POSTS.filter((res: any) => {
      return res.cateogryName.toLowerCase().includes(this.textFillter.toLowerCase())
    },
    );
  }
  //#endregion
  //#region  sort data
  sortOrder: { key: string; reverse: boolean } = { key: '', reverse: false };

  sortObjects(key: string): void {
    this.sortOrder.reverse = !this.sortOrder.reverse;
    this.sortOrder.key = key;
    this.POSTS.sort((a: any, b: any) => {
      const valueA = a[key] ?? '';
      const valueB = b[key] ?? '';

      if (valueA < valueB) {
        return this.sortOrder.reverse ? 1 : -1;
      } else if (valueA > valueB) {
        return this.sortOrder.reverse ? -1 : 1;
      } else {
        return 0;
      }
    });
  }
  //#endregion
  //#region  get data
  private subscription!: Subscription;

  page: number = 1;
  count: number = 0;
  tableSize: number = 10;
  tableSizes: any = [10, 20, 50];
  POSTS: any;
  onTableDataChange(event: any) {
    this.page = event;

  }
  onTableSizeChange(event: any): void {
    this.tableSize = event.target.value;
    this.page = 1;

  }
  //#endregion

  ngOnInit(): void {

    // Khi component được khởi tạo, fetch dữ liệu lần đầu
    this.subscription = this.service.data$.subscribe(data => {
      this.POSTS = data;
    });
    this.service.fetchData();
  }

  loadData(){
    this.service.fetchData();
  }


  //#region  delete product
  processDelete(item: any) {
    // Swal.fire({
    //   title: "Are you sure?",
    //   text: "You won't be able to revert this!",
    //   icon: "warning",
    //   showCancelButton: true,
    //   confirmButtonColor: "#3085d6",
    //   cancelButtonColor: "#d33",
    //   confirmButtonText: "Yes, delete it!"
    // }).then((result) => {
    //   if (result.isConfirmed) {
    //     this.service.deleteProduct(item).subscribe(res => {
    //       Swal.fire({
    //         title: "Deleted!",
    //         text: "Đã xóa thành công sản phẩm.",
    //         icon: "success"
    //       });
    //       this.service.fetchData();
    //     }, error => {
    //       console.log(error)
    //       Swal.fire({
    //         title: "Error!",
    //         text: "Có lỗi xảy ra trong quá trình thực hiện xóa.",
    //         icon: "error"
    //       });
    //     });

    //   }
    // });
  }
  //#endregion

  //#region update product
  openDialogUpdate(data: any) {
    const dialogConfig = new MatDialogConfig();
    dialogConfig.data = data;
    dialogConfig.width = '1200px';
    dialogConfig.autoFocus = false;
    dialogConfig.disableClose = true;
    dialogConfig.height = '750px';
    const dialogRef = this.dialog.open(CategoryUpdateComponent, dialogConfig);

    dialogRef.afterClosed().subscribe(result => {
      console.log('clode update form');
    });
  }
  //#endregion

  //#region add product
  openDialogAddCategory() {
    const dialogConfig = new MatDialogConfig();
    dialogConfig.width = '1200px';
    dialogConfig.autoFocus = false;
    dialogConfig.disableClose = true;
    dialogConfig.height = '750px';
    const diaRef = this.dialog.open(CategoryAddComponent, dialogConfig);

    diaRef.afterClosed().subscribe(rs => {
      if(rs === 'success'){
        this.loadData();
      }
    })
  }
  //#endregion


  ngOnDestroy(): void {
    //Called once, before the instance is destroyed.
    //Add 'implements OnDestroy' to the class.
    if (this.subscription) {
      this.subscription.unsubscribe();
      console.log('destroy');
    }

  }

}
