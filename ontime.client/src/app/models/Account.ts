import { Currencies } from "./Currencies";
import { DebitAndCredits } from "./DebitAndCredits";

export class Account {  
    AccountCode:string;
    AccountName: String;
    Currencey: Currencies;
    DebitAndCredits:Array<DebitAndCredits>=[];    
}
