import { HttpClientJsonpModule, HttpClientModule } from '@angular/common/http';
import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MaterialModule } from './material.module';
import { NgxSpinnerModule } from 'ngx-spinner';
import { DragDropModule } from '@angular/cdk/drag-drop';
import { BrowserAnimationsModule }from '@angular/platform-browser/animations'
import { ScrollingModule } from '@angular/cdk/scrolling';
import { SidebarComponent } from './sidebar/sidebar.component';
import { UsersComponent } from './users/users.component';
import { RegisterUserComponent } from './register-user/register-user.component';
import { BsDatepickerModule } from 'ngx-bootstrap/datepicker'
import { TransactionsComponent } from './transactions/transactions.component';
import { ReceiptComponent } from './receipt/receipt.component';
import { NgbModule } from '@ng-bootstrap/ng-bootstrap';
import { ConfirmComponent } from './confirm/confirm.component';
import { MessageComponent } from './message/message.component';
import { LoginComponent } from './login/login.component';
import { UserProfilesComponent } from './user-profiles/user-profiles.component';
import { AvatarComponent } from './avatar/avatar.component';
import { UploadComponent } from './upload/upload.component';
import { WelcomepageComponent } from './welcomepage/welcomepage.component';
import { HomeComponent } from './home/home.component';
//import { NgxIntlTelInputModule } from 'ngx-intl-tel-input';
//import { NgxIntlTelInputModule } from 'ngx-intl-tel-input';
//import { NgxIntlTelInputModule } from 'ngx-intl-tel-input/lib/ngx-intl-tel-input.module';
//import { NgxIntlTelInputModule } from 'ngx-intl-tel-input';
//import { NgxIntlTelInputModule } from 'ngx-intl-tel-input/lib/ngx-intl-tel-input.module';




@NgModule({
  declarations: [
    AppComponent,
    ConfirmComponent,
    SidebarComponent,
    UsersComponent,
    RegisterUserComponent,
    TransactionsComponent,
    ReceiptComponent,
    MessageComponent,
    LoginComponent,
    WelcomepageComponent,
    UploadComponent,
    UserProfilesComponent,    
    AvatarComponent,
    HomeComponent
  ],
  imports: [
    BrowserModule, 
    HttpClientModule,
    AppRoutingModule, 
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    HttpClientJsonpModule,
    BrowserAnimationsModule,
    MaterialModule,
    ScrollingModule,
    DragDropModule,
    NgxSpinnerModule,
    //NgxIntlTelInputModule,
    BsDatepickerModule.forRoot(),
    NgbModule,
  ],
  providers: [],
  bootstrap: [AppComponent]
})
export class AppModule { }
