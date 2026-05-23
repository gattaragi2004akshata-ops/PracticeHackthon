import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Injectable({
providedIn:'root'
})

export class PaymentService {

apiUrl='https://localhost:7101/api/Payment';

constructor(
private http:HttpClient
){}

makePayment(data:any){

return this.http.post(
this.apiUrl,
data
);

}

refundPayment(id:any){

return this.http.put(

`${this.apiUrl}/refund/${id}`,

{}

);

}

}