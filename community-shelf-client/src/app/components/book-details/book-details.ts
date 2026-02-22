import { Component, OnInit, inject } from '@angular/core';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { Book } from '../../models/book';
import { BookService } from '../../services/book';

@Component({
  selector: 'app-book-details',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './book-details.html',
  styleUrls: ['./book-details.scss']
})
export class BookDetailsComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private bookService = inject(BookService);

  bookId: string | null = '';
  book: Book | undefined;

  ngOnInit() {
    this.bookId = this.route.snapshot.paramMap.get('id');

    if (this.bookId) {
      const id = parseInt(this.bookId, 10);
      this.book = this.bookService.books().find(b => b.id === id);
    }
  }

  contactOwner() {
    if (this.book?.phonenumber) {
      window.location.href = `tel:${this.book.phonenumber}`;
    }
  }
}