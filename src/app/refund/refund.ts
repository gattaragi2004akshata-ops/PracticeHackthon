import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { PaymentService } from '../services/payment.service';

@Component({

selector:'app-refund',

standalone:true,

imports:[
FormsModule,
CommonModule
],

templateUrl:'./refund.html',

styleUrl:'./refund.css'

})

export class RefundComponent{

refundId='';

constructor(
private paymentService:PaymentService
){}

refundPayment(){

this.paymentService
.refundPayment(this.refundId)
.subscribe({

next:(response:any)=>{

alert(
"Refund Successful"
);

console.log(response);

},

error:(error:any)=>{

alert(
"Refund Failed"
);

console.log(error);

}

});

}

}