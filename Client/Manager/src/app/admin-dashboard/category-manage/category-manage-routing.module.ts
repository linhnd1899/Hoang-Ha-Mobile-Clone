
import { Route, RouterModule, Routes } from "@angular/router";
import { CategoryListComponent } from "./category-list/category-list.component";
import { Breadcrumb } from "primeng/breadcrumb";
import { NgModule } from "@angular/core";

const routes: Routes = [
  {
    path: '', component: CategoryListComponent, data: { breadcrumb: 'Danh mục sản phẩm'}
  }
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class CategoryManageRoutingModule { }