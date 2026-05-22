import { Routes } from '@angular/router';

import { BookListComponent } from './components/book-list/book-list';
import { BookForm } from './components/book-form/book-form';

export const routes: Routes = [

  {
    path:'',
    component: BookListComponent
  },

  {
    path:'add-book',
    component: BookForm
  }

];

