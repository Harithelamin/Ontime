import { Component, OnInit } from '@angular/core';
import { NgxSpinnerService } from 'ngx-spinner';

@Component({
  selector: 'app-home',
  templateUrl: './home.component.html',
  styleUrl: './home.component.css'
})
export class HomeComponent implements OnInit {
  constructor(
    //private authService: AuthService,
    //private snackBar: MatSnackBar,
    //private dialog: MatDialog,
    //private dataService: UsersService,
    private spinnerService: NgxSpinnerService) {  }
  spinner(){
    /** spinner starts on init */
    this.spinnerService.show();

    setTimeout(() => {
      /** spinner ends after 5 seconds */
      this.spinnerService.hide();
    }, 1000);
    
  }  
  ngOnInit(): void {
    this.spinner();
  }

}
