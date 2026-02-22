import { Component, OnInit, inject } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, RouterModule, Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { BookService } from '../../services/book';
import { Book } from '../../models/book';

@Component({
  selector: 'app-book-edit',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './book-edit.html',
  styleUrls: ['./book-edit.scss']
})
export class BookEditComponent implements OnInit {
  private fb = inject(FormBuilder);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private bookService = inject(BookService);

  form!: FormGroup;
  bookId: number | null = null;
  isEditMode = false;
  loading = false;
  errorMessage = '';

  ngOnInit() {
    const id = this.route.snapshot.paramMap.get('id');
    this.isEditMode = !!id;
    this.bookId = id ? parseInt(id, 10) : null;

    this.form = this.fb.group({
      title: ['', [Validators.required, Validators.minLength(2)]],
      author: ['', [Validators.required, Validators.minLength(2)]],
      owner: ['', [Validators.required, Validators.minLength(2)]],
      phonenumber: ['', [Validators.required, Validators.pattern(/^[0-9\-\+]+$/)]],
      email: ['', [Validators.required, Validators.email]],
      isAvailable: [true]
    });

    if (this.isEditMode && this.bookId) {
      const book = this.bookService.books().find(b => b.id === this.bookId);
      if (book) {
        this.form.patchValue(book);
      } else {
        this.errorMessage = 'ספר לא נמצא';
      }
    }
  }

  onSave() {
    if (this.form.invalid) return;

    this.loading = true;
    const formData = this.form.value;

    if (this.isEditMode && this.bookId) {
      // עדכון
      this.bookService.updateBook({ ...formData, id: this.bookId } as Book)
        .subscribe({
          next: () => {
            this.loading = false;
            this.router.navigate(['/']);
          },
          error: err => {
            this.loading = false;
            this.errorMessage = 'שגיאה בעדכון הספר';
            console.error(err);
          }
        });
    } else {
      // הוספה
      this.bookService.addBook(formData)
        .subscribe({
          next: () => {
            this.loading = false;
            this.router.navigate(['/']);
          },
          error: err => {
            this.loading = false;
            this.errorMessage = 'שגיאה בהוספת הספר';
            console.error(err);
          }
        });
    }
  }

  onDelete() {
    if (!this.isEditMode || !this.bookId) return;
    if (!confirm('האם אתה בטוח שברצונך למחוק את הספר הזה?')) return;

    this.loading = true;
    this.errorMessage = '';
    this.bookService.deleteBook(this.bookId).subscribe({
      next: () => {
        this.loading = false;
        alert('הספר נמחק בהצלחה');
        this.router.navigate(['/']);
      },
      error: err => {
        this.loading = false;
        this.errorMessage = 'שגיאה במחיקת הספר: ' + (err?.error?.message || err?.message || 'בעיה לא ידועה');
        console.error('Delete error:', err);
      }
    });
  }

  onCancel() {
    this.router.navigate(['/']);
  }
}
