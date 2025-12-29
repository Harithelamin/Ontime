import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environments';
import { BehaviorSubject, Observable, map } from 'rxjs';
import { Router } from '@angular/router';
import { User } from '../models/users';

const httpOptions = {  headers: new HttpHeaders({ 'Content-Type': 'application/json' })}
const baseUrl = `${environment.authUrl}`;
const key = `${environment.key}`;


@Injectable({
  providedIn: 'root'
})
export class AuthService {
 
  userData = new BehaviorSubject<User>(new User());
  constructor(private http: HttpClient, private router: Router) {}

  login(userDetails: User) {
    console.log(userDetails);
    return this.http.post<any>(baseUrl + 'Login', userDetails)  
      .pipe(map(response => {
        localStorage.setItem(key, response.token);
        this.setUserDetails();
        return response;
      }));
  }

  setUserDetails() {
    if (localStorage.getItem(key)) {
      const userDetails = new User();
      const decodeUserDetails = JSON.parse(window.atob(localStorage.getItem(key) !.split('.')[1]));

      userDetails.userName = decodeUserDetails.sub;
      userDetails.fullName = decodeUserDetails.fullName;
      userDetails.isLoggedIn = true;
      userDetails.role = decodeUserDetails.role;     

      this.userData.next(userDetails);
    }
  }
  public get currentUserValue(): User {
    return this.userData.value;
  }

  logout() {
    localStorage.removeItem(key);
    this.router.navigate(['/login']);
    this.userData.next(new User());
  } 
}
