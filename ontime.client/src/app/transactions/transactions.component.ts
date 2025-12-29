
import { Component, OnInit } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule, FormControl  } from '@angular/forms';
import { Account } from '../models/Account';
import { ActivatedRoute, Router } from '@angular/router';
import { AccountsService } from '../services/accounts.service';
import { EMPTY, first } from 'rxjs';
import { Currencies } from '../models/Currencies';
import { Customers } from '../models/Customers';
import { DebitAndCredits } from '../models/DebitAndCredits';
import { Agents } from '../models/Agents';
import { Transactions } from '../models/Transaction';
import { AgentDetails } from '../models/AgentDetails';
import { User } from '../models/users';
import { NgxSpinnerService } from 'ngx-spinner';
import { TransactionService } from '../services/transactions.service';
import { UserRole } from '../models/roles';
import { AuthService } from '../services/auth.service';


@Component({
  selector: 'app-transactions',
  templateUrl: './transactions.component.html',
  styleUrls: ['./transactions.component.css']
})
export class TransactionsComponent implements OnInit {

  transactionsForm!: FormGroup;
  id!: number;
  isAddMode!: boolean;
  loading = false;
  submitted = false;
  transaction!: Transactions;
  account!: Account;
  sender!: Customers;
  beneficiary?: Customers;
  debitOperation?:DebitAndCredits;
  creditOperation?:DebitAndCredits;  
  //
  fromagents: any;
  fromaccounts: any;
  fromcurrencies: any;
  currentRate:any;
  //
  toagents: any;
  toaccounts: any;
  tocurrencies: any;
  //Debit
  DebitCurrencey?:string;
  DebitAmount:number=0;
  DebitCommision: number=0;
  DebitTotal: number=0;

  //Credit
  CreditCurrencey?:string;
  CreditAmount:number=0;
  CreditCommision:number=0;
  CreditTotal: number=0;


  //Rate
  Rate:number=1;
  errorMessage: any;

  //for login
  userDataSubscription: any;
  userData = new User();
  userRole = UserRole;
  isLoggedIn: any;

    constructor(
      private authService: AuthService,     
      private formBuilder: FormBuilder,
      private route: ActivatedRoute,
      private router: Router,
      private transactionsService: TransactionService,
      private accountsService: AccountsService, 
      private spinnerService: NgxSpinnerService

  ) {
    this.userDataSubscription = this.authService.userData.asObservable().subscribe(data => {
      this.userData = data;
    });
  }
  spinner(){
    /** spinner starts on init */
    this.spinnerService.show();

    setTimeout(() => {
      /** spinner ends after 5 seconds */
      this.spinnerService.hide();
    }, 1000);
    
  }
  ngOnInit() {
    //check login
    if (!this.userData.isLoggedIn) {
      this.router.navigate(['/']);
    } 
    this.spinner()
    this.accountsService.getAgents().subscribe(
      data => this.fromagents = data
    );
    this.accountsService.getAgents().subscribe(
      data => this.toagents = data
    );


    this.transactionsForm = new FormGroup({
      SenderMobileNo: new FormControl('',[Validators.required, Validators.pattern("[0-9 ]{9}")]),
      SenderFullName: new FormControl('', [Validators.pattern('[a-zA-Z\u0600-\u06FF ]*')]),
      SenderWhatsNo: new FormControl('',[Validators.required, Validators.pattern("[0-9 ]{9}")]),
      SenderMethod: new FormControl('', Validators.required),
      SnderAccountName: new FormControl('', Validators.required),
      SnderAccountNumber: new FormControl('', Validators.required),
      BeneficiaryMobileNo: new FormControl('',[Validators.required, Validators.pattern("[0-9 ]{9}")]),
      BeneficiaryFullName: new FormControl('', [Validators.required ,Validators.minLength(10),Validators.pattern("[a-zA-Z\u0600-\u06FF ]*")]),
      BeneficiaryWhatsNo: new FormControl('',[Validators.required, Validators.pattern("[0-9 ]{9}")]),
      BeneficiaryMethod: new FormControl('', Validators.required),
      BeneficiaryAccountName: new FormControl('', Validators.required),
      BeneficiaryAccountNumber: new FormControl('', Validators.required),

      DebitAgent: new FormControl('', Validators.required),
      DebitAccount: new FormControl('', Validators.required),
      DebitCurrencey: new FormControl('',Validators.required),

      DebitAmount:new FormControl('', Validators.required),
      DebitCommision: new FormControl('', Validators.required),  
      DebitTotal:new FormControl('', Validators.required),

      CreditAgent: new FormControl('', Validators.required),
      CreditAccount: new FormControl('', Validators.required),
      CreditCurrencey: new FormControl('', Validators.required),
 
      Rate: new FormControl('', Validators.required),

      CreditAmount: new FormControl('', Validators.required),

 
    });
    this.transactionsForm.get("DebitCurrencey")?.disable();
    this.transactionsForm.get("CreditCurrencey")?.disable();
    this.transactionsForm.get("DebitTotal")?.disable();
    this.transactionsForm.get("CreditAmount")?.disable();
  }

  onChangeSenderMobileNo(SenderMobileNo:number)
  {
    this.transactionsForm.get("SenderWhatsNo").patchValue(SenderMobileNo);
  }
  onChangeBeneficiaryMobileNo(BeneficiaryMobileNo:number)
  {
    this.transactionsForm.get("BeneficiaryWhatsNo").patchValue(BeneficiaryMobileNo );
  }
  onChangeFromAgent(agent: string) {
    if (agent) {
      this.accountsService.getAccounts(agent).subscribe(
        data => {
          this.fromaccounts = data;
          this.fromcurrencies = null;          
        });
    } else {
      this.fromaccounts = null;
      this.fromcurrencies = null;
    }
  }
  onChangeFromAccount(account: string) {
    if (account) {
      this.accountsService.getCurrencies(account).subscribe(
        data => {
          this.fromcurrencies = data; 
          this.DebitCurrencey=this.fromcurrencies.currenceyCode; 
          this.transactionsForm.get("DebitCurrencey").patchValue(this.DebitCurrencey);
          this.transactionsForm.get("DebitCurrencey")?.disable();  
        });
    } else {
      this.fromaccounts = null;
      this.fromcurrencies = null;

    }
  }
  onSelectedDebitCurrencey(DebitCurrencey:string)
  {
    if (DebitCurrencey) {
      this.DebitCurrencey=DebitCurrencey;       
    }

  }
  onSelectedCreditCurrencey(CreditCurrencey:string)
  {
    if (CreditCurrencey) {
      this.CreditCurrencey=CreditCurrencey;
          this.getRate();
          this.sum();
    }
    console.log("credit currencesy was selected")
  }
  //
  onChangeToAgent(agent: string) {
    if (agent) {
      this.accountsService.getAccounts(agent).subscribe(
        data => {
          this.toaccounts = data;
          this.tocurrencies = null;          
        });
    } else {
      this.toaccounts = null;
      this.tocurrencies = null;
    }
  }
  onChangeToAccount(account: string) {
    if (account) {
      this.accountsService.getCurrencies(account).subscribe(
        data => {
          this.tocurrencies = data;  
          this.CreditCurrencey=this.tocurrencies.currenceyCode; 
          this.transactionsForm.get("CreditCurrencey").patchValue(this.CreditCurrencey);
          this.transactionsForm.get("CreditCurrencey")?.disable(); 
          this.getRate();
          this.sum();
        });
    } else {
      this.toaccounts = null;
      this.tocurrencies = null;
    }
  }
  onChangeRate(rate:number)
  {
    this.Rate=rate;
    this.DebitTotal= this.DebitAmount+this.DebitCommision;
    this.transactionsForm.get("DebitCommision").patchValue(this.DebitCommision);
    this.transactionsForm.get("DebitTotal").setValue(this.DebitTotal);
    this.Rate=rate;
    console.log("new rate is ", this.Rate);                
    this.CreditAmount = this.DebitTotal * this.Rate;
    this.transactionsForm.get("CreditAmount").setValue(this.CreditAmount);
  }
  getRate() 
  {
    console.log("hallo");
    if(this.DebitCurrencey!= null && this.CreditCurrencey!=null)
    {
      try
      {
        this.accountsService.getRate(this.DebitCurrencey, this.CreditCurrencey).subscribe(
          data => {
            this.currentRate = data;  
              this.transactionsForm.get("Rate").setValue(this.currentRate.rate);
              this.Rate=this.currentRate.rate;                 
              this.CreditAmount = this.DebitTotal * this.Rate;
              this.transactionsForm.get("CreditAmount").setValue(this.CreditAmount);
          });
      }
      catch (e) {
      console.error(e);
    }
    console.log("DebitCurrencey or CreditCurrencey not selected.")
  }    

  }


  onChangeSenderMethod(SenderMethod:string)
  {    
    if (SenderMethod == 'Cash')
    {
      this.transactionsForm.get("SnderAccountName").patchValue(null);
      this.transactionsForm.get("SnderAccountName")?.disable();
      this.transactionsForm.get("SnderAccountNumber").patchValue(null);
      this.transactionsForm.get("SnderAccountNumber")?.disable();
    }
    else
    {
      this.transactionsForm.get("SnderAccountName").patchValue(null);
      this.transactionsForm.get("SnderAccountName")?.enable();
      this.transactionsForm.get("SnderAccountNumber").patchValue(null);
      this.transactionsForm.get("SnderAccountNumber")?.enable();

    }
  }
  onChangeBeneficiaryMethod(BeneficiaryMethod:string)
  {
    if (BeneficiaryMethod == 'Cash')
    {
      this.transactionsForm.get("BeneficiaryAccountName").patchValue("Null");
      this.transactionsForm.get("BeneficiaryAccountName")?.disable();
      this.transactionsForm.get("BeneficiaryAccountNumber").patchValue("Null");
      this.transactionsForm.get("BeneficiaryAccountNumber")?.disable();
    }
    else
    {
      this.transactionsForm.get("BeneficiaryAccountName").patchValue(null);
      this.transactionsForm.get("BeneficiaryAccountName")?.enable();
      this.transactionsForm.get("BeneficiaryAccountNumber").patchValue(null);
      this.transactionsForm.get("BeneficiaryAccountNumber")?.enable();
    }
  }
  onChangeDebitAmount(DebitAmount:number)
  {
    this.DebitAmount=DebitAmount;    
    this.sum();
  }
  onChangeDebitCommision(DebitCommision:number)
  {    
    this.DebitCommision=DebitCommision;
    this.sum();
  }
  sum():void
  {
    this.getRate();
    this.DebitTotal= this.DebitAmount+this.DebitCommision;
    this.CreditTotal= this.CreditAmount+this.CreditCommision;
    this.transactionsForm.get("DebitCommision").patchValue(this.DebitCommision);
    this.transactionsForm.get("DebitTotal").setValue(this.DebitTotal);
  }

  onSubmit() {
    this.sum();
    this.transaction= new Transactions();
    this.transaction.IssuedBy = new User;
    this.transaction.IssuedBy.userName= "Admin";
    this.transaction.DeliveredBy= new User();
    this.transaction.Sender= new Customers();
    this.transaction.Sender.MobileNo=this.transactionsForm.value.SenderMobileNo.toString();
    this.transaction.Sender.WhatsNo= this.transactionsForm.value.SenderWhatsNo.toString();
    this.transaction.Sender.FullName= this.transactionsForm.value.SenderFullName;
    this.transaction.Sender.PaymentMethod=this.transactionsForm.value.SenderMethod;
    this.transaction.Sender.AccountName=this.transactionsForm.value.SnderAccountName;
    this.transaction.Sender.AccountNumber=this.transactionsForm.value.SnderAccountNumber;
    this.transaction.Beneficiary= new Customers();
    this.transaction.Beneficiary.MobileNo=this.transactionsForm.value.BeneficiaryMobileNo.toString();
    this.transaction.Beneficiary.WhatsNo= this.transactionsForm.value.BeneficiaryWhatsNo.toString();
    this.transaction.Beneficiary.FullName= this.transactionsForm.value.BeneficiaryFullName;
    this.transaction.Beneficiary.PaymentMethod=this.transactionsForm.value.BeneficiaryMethod;
    this.transaction.Beneficiary.AccountName=this.transactionsForm.value.BeneficiaryAccountName;
    this.transaction.Beneficiary.AccountNumber=this.transactionsForm.value.BeneficiaryAccountNumber;
  
    this.debitOperation=new DebitAndCredits();
    this.debitOperation.DebitOrCredit="Debit";
    this.debitOperation.Amount=this.transactionsForm.value.DebitAmount;
    this.debitOperation.Commision=this.transactionsForm.value.DebitCommision;
    this.debitOperation.Total=this.DebitTotal;

    this.creditOperation= new DebitAndCredits();
    this.creditOperation.DebitOrCredit="Credit";
    this.creditOperation.Amount=this.CreditAmount;
    this.creditOperation.Commision=this.CreditCommision;
    this.creditOperation.Total=this.CreditTotal;
 
    this.transaction.DebitDetails= new AgentDetails();
    this.transaction.DebitDetails.AgentCode=this.transactionsForm.value.DebitAgent;
    this.transaction.DebitDetails.AccountCode= this.transactionsForm.value.DebitAccount;
    this.transaction.DebitDetails.CurrenceyCode=this.DebitCurrencey;
    this.transaction.DebitDetails.DebitAndCredits=this.debitOperation;
    console.log(this.transaction.DebitDetails);

    this.transaction.CreditDetails= new AgentDetails();
    this.transaction.CreditDetails.AgentCode=this.transactionsForm.value.CreditAgent;
    this.transaction.CreditDetails.AccountCode= this.transactionsForm.value.CreditAccount;
    this.transaction.CreditDetails.CurrenceyCode=this.CreditCurrencey;
    this.transaction.CreditDetails.DebitAndCredits=this.creditOperation;

    
    console.log(this.transaction); 
    this.submitted = true;
    if (this.transactionsForm.invalid) { console.log("invalid form"); return;}
    this.loading = true; 

    console.log(this.transaction);     
    this.createTransaction();
    console.log("Ok. Its done");
    }
    //getReceipt(data:number){data=0;}
    
    
  
  createTransaction() {
    this.transactionsService.addTransaction(this.transaction)
    .subscribe((response) => {
      
      console.log("POST call successful value returned in body", response); 
      //console.log(response);
      this.transaction= new Transactions();
      this.transaction= response;
      this.id=response.id;
      console.log(this.id);
      this.router.navigate(['/receipt', this.id]);
      //this.router.navigate(['/receipt', this.transaction.Id]);
    },
     response => {
          console.log("POST call in error", response, response.status);   
             
      },
      () => {
          console.log("The POST observable is now completed.");
          this.recipt(this.id);
      });   
    
  }
  recipt(id:number)
  {
    //this.router.navigate(['/receipt'],{queryParams:{transaction: this.val}, queryParamsHandling: "preserve"});
    //this.router.navigate(['/receipt',this.id]);
    //console.log(this.id);

  }

      
     // next: ()=>{ this.router.navigate(['../listtransactions'], { relativeTo: this.route });}, error: error => {
       // this.loading = false;


  get p() { return this.transactionsForm.controls; }
  
}








