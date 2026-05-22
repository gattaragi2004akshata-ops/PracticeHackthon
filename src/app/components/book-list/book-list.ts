import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-book-list',

  standalone: true,

  imports: [CommonModule,RouterLink],

  templateUrl: './book-list.html',

  styleUrl: './book-list.css'
})
export class BookListComponent {

  books = [

    {
      title:'Clean Code',
      author:'Robert Martin',
      category:'Programming',
      price:599,
      isAvailable:true
    },

    {
      title:'Atomic Habits',
      author:'James Clear',
      category:'Self Help',
      price:450,
      isAvailable:false
    },

    {
      title:'Rich Dad Poor Dad',
      author:'Robert Kiyosaki',
      category:'Finance',
      price:399,
      isAvailable:true
    }

  ];
  editBook(book:any){

  alert('Edit Book: ' + book.title);

}

deleteBook(book:any){

  alert('Delete Book: ' + book.title);

}


}