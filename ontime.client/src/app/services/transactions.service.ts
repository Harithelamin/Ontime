import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse, HttpHeaders } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { Transactions } from '../models/Transaction';
import { Customers } from '../models/Customers';
import { User } from '../models/users';


const httpOptions = {  headers: new HttpHeaders({ 'Content-Type': 'application/json' }),Response}
//const baseUrl = `${environment.apiUrl}/user/`;



@Injectable({
  providedIn: 'root'
})
export class TransactionService {
  apiBaseUrl = 'http://localhost:80/api/Agents';


  constructor(private http: HttpClient) { }

  addTransaction(params:Transactions): Observable<any>{
    console.log("tr passed");
    console.log(params);
    return this.http.post<Transactions>(`${this.apiBaseUrl}/CreateTransaction`, params, httpOptions);
  }
  getTransactions(){
    return this.http.get<any>(`${this.apiBaseUrl}/GetTransactions`, httpOptions);
  }

  GetTransactionById(id:number) {
    return this.http.get<Transactions>(`${'https://localhost:7022/api/Agents/GetTransactionById'}/${id}`, httpOptions);
  }
  getUserById(id: string) {
    return this.http.get<User>(`${'https://localhost:7022/api/User/GetUserById'}/${id}`, httpOptions);
  }

  getByMobileNo(params:number) {
    return this.http.get<Customers>(`${'localhost:7022/api/Agents/CreateTransaction'}/${params}`, httpOptions);
  }

  getAgents() {
    return this.http.get(`${this.apiBaseUrl}/GetAgents`).pipe(
      catchError(this.handleError)
    );
  }
  
  getAccounts(agentCode: string) {
    return this.http.get(`${this.apiBaseUrl}/GetAccounts/${agentCode}`).pipe(
      catchError(this.handleError)
    );
  }
  getCurrencies(accountCode: string) {
    return this.http.get(`${this.apiBaseUrl}/GetAccountCurrencies/${accountCode}`).pipe(
      catchError(this.handleError)
    );
  }
  getRate(fromCur:string, toCur:string){
    return this.http.get(`${this.apiBaseUrl}/GetRate/${fromCur}/${toCur}`).pipe(
      catchError(this.handleError)
      );
    }
  
  getCities(stateId: number) {
    return this.http.get(`${this.apiBaseUrl}api/cities/${stateId}`).pipe(
      catchError(this.handleError)
    );
  }


  private handleError(error: HttpErrorResponse) {
    if (error.error instanceof ErrorEvent) {
      // A client-side or network error occurred. Handle it accordingly.
      console.error('An error occurred:', error.error.message);
    } else {
      // The backend returned an unsuccessful response code.
      // The response body may contain clues as to what went wrong,
      console.error(`Backend returned code ${error.status}, ` + `body was: ${error.error}`);
    }
    // return an observable with a user-facing error message
    return throwError('Something bad happened. Please try again later.');
  }
}













