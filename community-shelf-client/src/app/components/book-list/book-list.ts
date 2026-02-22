import { Component, OnInit, inject } from '@angular/core';
import { BookService } from '../../services/book';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { Book } from '../../models/book';

@Component({
  selector: 'app-book-list',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './book-list.html',
  styleUrls: ['./book-list.scss']
})
export class BookListComponent implements OnInit {
  // Dependency Injection (inject)
  bookService = inject(BookService);

  // LifeCycle Hook - חובה לפי ההנחיות
  ngOnInit(): void {
    this.bookService.loadBooks(); // קריאה לשרת ברגע שהקומפוננטה עולה
  }

  trackById(index: number, book: Book) {
    return book.id;
  }
}