import { Component, OnInit } from '@angular/core';
import { User } from './models/users';
import { AuthService } from './services/auth.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent{
  title = 'nileexpresss_v2.client';
  userData = new User();
  userDataSubscription: any;

  constructor(private authService: AuthService, private router: Router) {
    this.userDataSubscription = this.authService.userData.asObservable().subscribe(data => {
      this.userData = data;
    });
    }

  logout() {
    this.authService.logout();
    this.router.navigate(['/']);
  }
  ngOnInit(): void {
    console.log(this.userData);
  }
}

