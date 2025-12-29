import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { catchError, throwError } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AccountsService {
  apiBaseUrl = 'http://localhost:80/api/Agents';

  constructor(private http: HttpClient) { }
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
