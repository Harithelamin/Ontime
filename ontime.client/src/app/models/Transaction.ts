import { AgentDetails } from "./AgentDetails";
import { Customers } from "./Customers";
import { User } from "./users";

export class Transactions
{
    Id:number;
    TransactionDate: Date;
    IssuedBy:User
    Sender:Customers;
    Beneficiary:Customers;
    DebitDetails:AgentDetails;
    CreditDetails:AgentDetails;
    Rate:number;    
    Status:String;
    DeliveredBy:User;
    DeliveredDate:Date;
}
