import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { MatPaginator } from '@angular/material/paginator';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatTableDataSource } from '@angular/material/table';
import { NgxSpinnerService } from 'ngx-spinner';
import { UsersService } from '../services/users.service';
import { FormBuilder, FormControl, FormGroup, Validators } from '@angular/forms';
import Validation from '../utilities/validation';
import { Router } from '@angular/router';
import { ConfirmComponent } from '../confirm/confirm.component';
import { UserRole } from '../models/roles';
import { AuthService } from '../services/auth.service';
import { User } from '../models/users';

@Component({
  selector: 'app-users',
  templateUrl: './users.component.html',
  styleUrl: './users.component.css'
})
export class UsersComponent implements OnInit {

  displayedColumns: string[] = ['UserName', 'FullName', 'Email', 'Phone', 'Role', 'Action'];
  dataSource = new MatTableDataSource<User>();
  loading: boolean = false;

  registerForm!: FormGroup;
  submitted = false;
  curentUser: User;

  hideRegisterFormValue: boolean = true;
  hideUsersListValue: boolean = true;
  hideAddUserButtonValue: boolean = true;
  
  @ViewChild(MatPaginator) paginator!: MatPaginator;
  id: any;
  error: any;
  avatar: any = '';
  imageresponse!: {dbPath: ''};
  data: User; 

  userDataSubscription: any;
  userData = new User();
  userRole = UserRole;
  isLoggedIn: any;


  constructor(
    private authService: AuthService,
    private snackBar: MatSnackBar,
    private dialog: MatDialog,
    private dataService: UsersService,
    private spinnerService: NgxSpinnerService,
    public formBuilder: FormBuilder,
    private route: Router) {  
      this.userDataSubscription = this.authService.userData.asObservable().subscribe(data => {
        this.userData = data;
      });
    }
  // convenience getter for easy access to form fields
  get f() { return this.registerForm.controls; }

  // show && hide functions
  hideRegisterForm() { this.hideRegisterFormValue = true; }
  hideUsersList(){ this.hideUsersListValue = true; }
  hideAddUserButton(){ this.hideAddUserButtonValue = true; }
  showRegisterForm() { this.hideRegisterFormValue = false; }
  showUsersList(){ this.hideUsersListValue = false; }
  showAddUserButton(){ this.hideAddUserButtonValue = false; }

  //Spinner function
  spinner(){
    /** spinner starts on init */
    this.spinnerService.show();

    setTimeout(() => {
      /** spinner ends after 5 seconds */
      this.spinnerService.hide();
    }, 1000);    
  }

  async ngOnInit() {
    //check if logedin
    if (!this.userData.isLoggedIn) {
      this.route.navigate(['home']);
    }   
    //show users list
    this.showUsersList();
    //show add user button
    this.showAddUserButton();
    this.spinner();
    this.loading=true;
    this.getdata();

    this.dataSource.paginator = this.paginator;    
  }
  
  uploadFinished = (event) => { 
    this.imageresponse = event; 
  }
  getdata(){
    this.dataService.getUsers().subscribe((res: any) => {
      this.dataSource.data = res;
      this.loading=false
    },       error => {
      this.error = error;
    }
  );
}

  getdatabac(){
    this.dataService.getUsers().subscribe((res: any) => {
      this.dataSource.data = res;
      this.loading=false
    });   
    console.log( this.dataSource);
  }
  addUser() {
    console.log("ok, i'm in adding form")
    if (this.data==null)
    {
      this.data= new User();     
    }
    //create form
    this.registerForm = new FormGroup({
      userName: new FormControl(''),
      fullName: new FormControl(''),
      phoneNumber: new FormControl(''),
      email: new FormControl(''),
      dateOfBirth: new FormControl(''),
      role: new FormControl(''),
      password: new FormControl(''),
      confirmPassword: new FormControl(''),
    });
    //form validation
    this.registerForm = this.formBuilder.group(
      {
        userName: [this.data.userName, Validators.required],
        fullName: [this.data.fullName,[Validators.required, Validators.minLength(6), Validators.maxLength(20)]],
        phoneNumber: [this.data.phoneNumber,[Validators.required, Validators.minLength(9), Validators.maxLength(10)]], 
        email: [this.data.email, [Validators.required, Validators.email]],
        dateOfBirth: [this.data.dateOfBirth,[Validators.required]],
        role: [this.data.role,[Validators.required]],
        password: ['',[Validators.required,Validators.minLength(6), Validators.maxLength(10)]],
        confirmPassword: ['', Validators.required],      
      },
      {
        validators: [Validation.match('password', 'confirmPassword')],
      }
    );

    //hide users list
    this.hideUsersList();
    //hide add user list
    this.hideAddUserButton();
    //show register user form
    this.showRegisterForm();
  }
  
  onReset() {}
  close() {
        //show users list
        this.showUsersList();
        //show add user list
        this.showAddUserButton();
        //hide register user form
        this.hideRegisterForm();
  }
  onSubmit() {
    this.submitted = true;

    // stop here if form is invalid
    if (this.registerForm.invalid) {
        return;
    }
    this.confirm()
  }
  confirm(){
    const confirmDialog = this.dialog.open(ConfirmComponent, {
      data: {
        title: 'Confirm register User',
        message: 'Are you sure, you want to register this user'
      }
    });
    confirmDialog.afterClosed().subscribe(result => {
      if (result === true) {
        this.register();        
      }
    });     
  }
  register() {
    //if (this.response.dbPath==null) {this.response.dbPath=}
    
    this.curentUser= new User()
    this.curentUser.provider="Local"
    this.curentUser.userName=this.registerForm.value.userName;
    this.curentUser.fullName=this.registerForm.value.fullName;
    this.curentUser.phoneNumber=this.registerForm.value.phoneNumber;
    this.curentUser.email= this.registerForm.value.email;
    this.curentUser.dateOfBirth=this.registerForm.value.dateOfBirth;
    this.curentUser.role=this.registerForm.value.role;
    this.curentUser.password=this.registerForm.value.password;
    //image handling
    //this.curentUser.imgPath= this.response.dbPath

    console.log(this.curentUser);
    console.log(this.curentUser)
    this.dataService.registerUser(this.curentUser)
    .subscribe((response) => {      
      console.log("POST call successful value returned in body", response); 
      console.log(response);
      this.curentUser= new User();
      this.curentUser= response;
      this.id=response.id;
      console.log(this.id);
    },
     response => {
          console.log("POST call in error", response, response.status);                
      },
      () => {
          console.log("The POST observable is now completed.");
          // dirct to userslist after submited
          //this.route.navigate(['/users']);
          //refresh users data
          this.getdata();
          this.close();

      });      
  }
 
  updateUser(data: User) {
    console.log(data);
    this.data=data;
    this.addUser();
  }
}