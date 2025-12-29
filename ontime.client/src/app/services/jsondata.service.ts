import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { delay, map, take } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class JsondataService {

  constructor(private http: HttpClient) { }
  public async getProducts() {
    return  await this.http.get('../assets/db.json/products').pipe(delay(1000)).pipe(map((response: any) => response)); 
  }
  public async toPromise(){
    await (await this.getProducts()).pipe(delay(2000))
    .toPromise()
    .then(t => {
      console.log("ToPromise [1]", t);
    });
  }
  
 
}
