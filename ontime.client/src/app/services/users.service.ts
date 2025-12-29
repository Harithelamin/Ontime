import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environments';
import { HttpClient, HttpEvent, HttpHeaders, HttpRequest } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable, catchError } from 'rxjs';
import { User } from '../models/users';


const httpOptions = {  headers: new HttpHeaders({ 'Content-Type': 'application/json' })}
const httpOptionWithFile ={ headers: new HttpHeaders({ "Content-Type": "multipart/form-data"})}

//const baseUrl = `${environment.usersUrl}` + '/api/Users/';
const baseUrl = `${environment.usersUrl}`;
const uploadUrl = `${environment.uploadUrl}`;



errorStatusList: [] = [
  { statusCode: 401, statusMsg: "Unauthorized", statusImg: "https://cdn.dribbble.com/users/285475/screenshots/2083086/dribbble_1.gif" },
  { statusCode: 400, statusMsg: "Bad Request", statusImg: "https://cdn.dribbble.com/users/285475/screenshots/2083086/dribbble_1.gif" },
  { statusCode: 404, statusMsg: "Page Not Found", statusImg: "https://cdn.dribbble.com/users/285475/screenshots/2083086/dribbble_1.gif" },
  { statusCode: 403, statusMsg: "Forbidden", statusImg: "https://cdn.dribbble.com/users/285475/screenshots/2083086/dribbble_1.gif" },
  { statusCode: 500, statusMsg: "Unexpected Error", statusImg: "https://cdn.dribbble.com/users/285475/screenshots/2083086/dribbble_1.gif" },
  { statusCode: 503, statusMsg: "Service Unavailable", statusImg: "https://cdn.dribbble.com/users/285475/screenshots/2083086/dribbble_1.gif" }
];


@Injectable({
  providedIn: 'root'
})

export class UsersService {
  constructor(private http: HttpClient) {}

  getUsers(): Observable<User[]> {
    return this.http.get<User[]>(baseUrl  + 'GetUsers');
  }      
  getUser(params:string): Observable<User[]> {
    console.log(params);
    return this.http.post<User[]>(baseUrl + 'GetUser', params, httpOptions);    
  }
  registerUser(params:User): Observable<any>{
    console.log("user passed");
    console.log(params);
    return this.http.post<User[]>(baseUrl + 'RegisterUser', params, httpOptions);
  }
  uploadAvatar(formData:any): Observable<any>{
    return this.http.post(uploadUrl + 'upload', formData, {reportProgress: true, observe: 'events'})
  }


  private baseUrl = 'http://localhost:8172';

  upload(file: File): Observable<HttpEvent<any>> {
    const formData: FormData = new FormData();

    formData.append('file', file);

    const req = new HttpRequest('POST', `${this.baseUrl}/upload`, formData, {
      reportProgress: true,
      responseType: 'json',
    });

    return this.http.request(req);
  }

  getFiles(): Observable<any> {
    return this.http.get(`${this.baseUrl}/files`);
  }
}
