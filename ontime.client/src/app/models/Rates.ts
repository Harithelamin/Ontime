import { Currencies } from "./Currencies";

export class Rates
{
    Id:number;
    DateOfRate:Date;
    FromCurrencies:Currencies;
    ToCurrencies:Currencies;
    Rate:Rates
}