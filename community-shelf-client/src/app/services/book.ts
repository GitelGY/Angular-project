import { Injectable, signal, computed, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Book } from '../models/book';
import { Observable, tap } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class BookService {
  
  private http = inject(HttpClient);
  private apiUrl = 'http://localhost:5000/api/books'; 

  // 1. Signal - מחזיק את מצב הספרים הנוכחי
  private booksSignal = signal<Book[]>([]);

  // 2. Computed - חישוב אוטומטי של כמות הספרים
  books = computed(() => this.booksSignal());
  availableBooksCount = computed(() => this.booksSignal().filter(b => b.isAvailable).length);

  // 3. HTTP + Observable - משיכת נתונים מהשרת
  loadBooks(): void {
    this.http.get<Book[]>(this.apiUrl).subscribe({
      next: (data) => this.booksSignal.set(data),
      error: (err) => console.error('שגיאה בטעינת ספרים מהשרת', err)
    });
  }

  // 4. POST - הוספת ספר חדש
  addBook(book: Omit<Book, 'id'>): Observable<Book> {
    return this.http.post<Book>(this.apiUrl, book).pipe(
      tap(saved => this.booksSignal.update(prev => [...prev, saved]))
    );
  }

  // PUT - עדכון ספר קיים
  updateBook(book: Book): Observable<Book> {
    return this.http.put<Book>(`${this.apiUrl}/${book.id}`, book).pipe(
      tap(updated => this.booksSignal.update(prev => prev.map(b => b.id === updated.id ? updated : b)))
    );
  }

  // מקומי - הוספה ללא שרת (לנוחות בפיתוח)
  addLocal(book: Omit<Book, 'id'>) {
    this.booksSignal.update(prev => {
      const nextId = prev.length ? Math.max(...prev.map(b => b.id)) + 1 : 1;
      return [...prev, { ...book, id: nextId }];
    });
  }

  // מקומי - עריכה ללא שרת
  editLocal(book: Book) {
    this.booksSignal.update(prev => prev.map(b => b.id === book.id ? { ...b, ...book } : b));
  }

  // DELETE - מחיקת ספר
  deleteBook(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`).pipe(
      tap(() => this.booksSignal.update(prev => prev.filter(b => b.id !== id)))
    );
  }
}