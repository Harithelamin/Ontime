import { Component, Inject, OnInit } from '@angular/core';
import { FormBuilder, FormControl, FormGroup, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialog, MatDialogRef } from '@angular/material/dialog';
import { User } from '../models/users';
import { AuthService } from '../services/auth.service';
import { moment } from 'ngx-bootstrap/chronos/testing/chain';
import { DatePipe } from '@angular/common';
import { ConfirmComponent } from '../confirm/confirm.component';
import { MessageComponent } from '../message/message.component';
import { UsersService } from '../services/users.service';

@Component({
  selector: 'app-register-user',
  templateUrl: './register-user.component.html',
  styleUrl: './register-user.component.css'
})
export class RegisterUserComponent implements OnInit {
  registerForm!: FormGroup;
  submitted = false;
  curentUser: User;
  id: any;
  router: any;
  pipe = new DatePipe('en-US');

  constructor(
    public formBuilder: FormBuilder,
    public dialogRef: MatDialogRef<RegisterUserComponent>,
              @Inject(MAT_DIALOG_DATA) public data: User,
    public authService: UsersService,
    private dialog: MatDialog,
    ) { }

  getData(){
    console.log("ok", this.data.dateOfBirth);
    if (this.data.dateOfBirth != null) {
      //this.data.dateOfBirth=new Date(this.data.dateOfBirth).toDateString()
    }
  }
  ngOnInit() {
    
    if (this.data==null)
    {
      this.data= new User();
    }
    this.dialogRef.updatePosition({ top: `2%`});
      this.registerForm = this.formBuilder.group({
          //dateOfBirth: [new Date()],
          userName: [this.data.userName, Validators.required],
          fullName: [this.data.fullName, Validators.required],
          phoneNumber: [this.data.phoneNumber, Validators.required],
          email: [this.data.email, [Validators.required, Validators.email]],
          dateOfBirth: [new Date(this.data.dateOfBirth) , [Validators.required]],
          role: [this.data.role, Validators.required],
          password: ['******', [Validators.required, Validators.minLength(6)]],
          confirmPassword: ['******', Validators.required],
      }, {
          //validator: MustMatch('password', 'confirmPassword')
      });
  }

  // convenience getter for easy access to form fields
  get f() { return this.registerForm.controls; }

  url: any = '';
  onSelectFile(event) {
    if (event.target.files && event.target.files[0]) {
      var reader = new FileReader();

      reader.readAsDataURL(event.target.files[0]); // read file as data url

      reader.onload = (event) => {
        // called once readAsDataURL is completed
        this.url = event.target.result;
        console.log(this.url);
      };
    }
  }
  public delete() {
    this.url = null;
  }


  onSubmit() {
      this.submitted = true;

      // stop here if form is invalid
      if (this.registerForm.invalid) {
          return;
      }

      // display form values on success
      //alert('SUCCESS!! :-)\n\n' + JSON.stringify(this.registerForm.value, null, 4));
      //this.register();
      this.confirm()


  }

  onReset() {
      this.submitted = false;
      this.registerForm.reset();
  }
  register() {
    
    this.curentUser= new User()
    this.curentUser.provider="Local"
    this.curentUser.userName=this.registerForm.value.userName;
    this.curentUser.fullName=this.registerForm.value.fullName;
    this.curentUser.phoneNumber=this.registerForm.value.phoneNumber;
    this.curentUser.email= this.registerForm.value.email;
    this.curentUser.dateOfBirth=this.registerForm.value.dateOfBirth;
    this.curentUser.role=this.registerForm.value.role;
    this.curentUser.password=this.registerForm.value.password;
    console.log(this.curentUser)
    this.authService.registerUser(this.curentUser)
    .subscribe((response) => {      
      console.log("POST call successful value returned in body", response); 
      console.log(response);
      this.curentUser= new User();
      this.curentUser= response;
      this.id=response.id;
      console.log(this.id);
      //this.openAlertDialog()
      this.dialogRef.close(); 
    },
     response => {
          console.log("POST call in error", response, response.status);                
      },
      () => {
          console.log("The POST observable is now completed.");
          //this.recipt(this.id);
      });   
    
  }
  reloadCurrentRoute() {
    const currentUrl = this.router.url;
    this.router.navigateByUrl('/', { skipLocationChange: true }).then(() => {
      this.router.navigate(['/']);
    });
  }
  close(){
    this.dialogRef.close();      
  }
  openAlertDialog() {
    setTimeout(() => {
      this.dialog.open(MessageComponent, {
        data: {
          icon: 'Check',
          message: 'This Alert Dialog opened asynchronously'
        }
      });
    }, 200);
    }
    confirm()
    {
      const confirmDialog = this.dialog.open(ConfirmComponent, {
        data: {
          title: 'Confirm register User',
          message: 'Are you sure, you want to register this user'
        }
      });
      confirmDialog.afterClosed().subscribe(result => {
        if (result === true) {
          this.register();
          //this.employeeList = this.employeeList.filter(item => item.employeeId !== employeeObj.employeeId);
        }
      });     

    }
  }
  




export function MustMatch(controlName: string, matchingControlName: string) {
  return (formGroup: FormGroup) => {
      const control = formGroup.controls[controlName];
      const matchingControl = formGroup.controls[matchingControlName];

      if (matchingControl.errors && !matchingControl.errors.mustMatch) {
          return;
      }
      if (control.value !== matchingControl.value) {
          matchingControl.setErrors({ mustMatch: true });
      } else {
          matchingControl.setErrors(null);
      }
  }
}