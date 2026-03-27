import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { BehaviorSubject, map, Observable } from 'rxjs';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class CategoryService {

  private dataSubject = new BehaviorSubject<any>(null);
  public data$ = this.dataSubject.asObservable();

  constructor(private http: HttpClient) { }

  fetchData() {
    this.getListCategory().subscribe(
      (data) => {
        this.dataSubject.next(data);
      },
      (error) => {
        console.error('Error fetching data:', error);
      }
    );
  }

  getListCategory() : Observable<any>{
    return this.http.get(environment.apiUrl + '/api/get-categories').pipe(
      map((res: any) => res.response.data.categoryResponseList)
    );
  }

  getCategory(categoryId: string) : Observable<any>{
    return this.http.get(environment.apiUrl + '/api/get-category-by-id?categoryId=' + categoryId).pipe(
      map((res: any) => res.response.data)
    )
  }

  getToken() {
    return sessionStorage.getItem("token_admin")?.toString();
  }

  createCategory(category: any) : Observable<any>{
    console.log(category)
    const options = {
      headers: new HttpHeaders().append("Authorization", "Bearer " + this.getToken())
    };
    options.headers.append("Content-Type", "application/json")
    return this.http.post(environment.apiUrl + '/api/create-category', category, options)
  }

  getParentCategory() : Observable<any>{
    return this.http.get(environment.apiUrl + '/api/get-parent-categories').pipe(
      map((res: any) => res.response.data.categoryResponseList)
    );
  }

}
