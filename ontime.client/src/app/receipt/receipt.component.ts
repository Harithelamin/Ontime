import { Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { ActivatedRoute, ParamMap } from '@angular/router';
import { Transactions } from '../models/Transaction';
import { TransactionService } from '../services/transactions.service';


@Component({
  selector: 'app-receipt',
  templateUrl: './receipt.component.html',
  styleUrls: ['./receipt.component.css']
})
export class ReceiptComponent implements OnInit {

  private sub: any; 
  id: number;
  result: any

  constructor(
    private route: ActivatedRoute, 
    private transactionService: TransactionService,
    )  { }
    @ViewChild('pdfTable') pdfTable: ElementRef;

    getData(_id: number):void{
      this.transactionService.GetTransactionById(this.id)
      .subscribe((_result:Transactions)=>{
        this.result=_result;
        console.log(this.result);
      })
    }
  
    ngOnInit(): void {
      this.route.paramMap.subscribe((params: ParamMap) => {
        this.id = +params.get('id')
        console.log(this.id);
        this.getData(this.id);
      })
    }
 
  print():void{ this.downloadAsPDF();}
  downloadAsPDF() {
    throw new Error('Method not implemented.');
  }

  
     
  }
  

//Refencess
//https://www.itsolutionstuff.com/post/how-to-convert-html-into-pdf-in-angular-11example.html?utm_content=cmp-true
//https://www.itsolutionstuff.com/post/angular-convert-html-to-pdf-file-exampleexample.html