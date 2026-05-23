import { Routes } from '@angular/router';

import { PaymentComponent } from './payment/payment';
import { RefundComponent } from './refund/refund';

export const routes: Routes = [

{
path:'',
component:PaymentComponent
},

{
path:'refund',
component:RefundComponent
}

];