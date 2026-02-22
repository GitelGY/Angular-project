import { Routes } from '@angular/router';
import { BookListComponent } from './components/book-list/book-list';
import { BookDetailsComponent } from './components/book-details/book-details';
import { BookEditComponent } from './components/book-edit/book-edit';

export const routes: Routes = [
  { path: '', component: BookListComponent },
  { path: 'book/:id', component: BookDetailsComponent },
  { path: 'book-edit/:id', component: BookEditComponent },
  { path: 'book-new', component: BookEditComponent },
];