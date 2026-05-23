import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { PaymentService } from '../services/payment.service';

@Component({

selector:'app-payment',

standalone:true,

imports:[
FormsModule,
CommonModule
],

templateUrl:'./payment.html',

styleUrl:'./payment.css'

})

export class PaymentComponent{

payment={

bookingID:'',
customerName:'',
amount:'',
paymentMethod:'',
upiId:'',
cardNumber:'',
expiry:'',
cvv:''

};

constructor(
private paymentService:PaymentService,
private router:Router
){}


submitPayment(){

this.paymentService
.makePayment(this.payment)
.subscribe({

next:(response:any)=>{

alert("Payment Successful");

},

error:(error:any)=>{

alert("Payment Failed");

}

});

}


goToRefund(){

this.router.navigate(
['/refund']
);

}

}