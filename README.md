# CommunityShelf - Book Management System

## סקירה כללית
מערכת Full-Stack לניהול ספרייה קהילתית. הפרויקט כולל ממשק משתמש מתקדם ב-Angular ושרת REST API ב-C# .NET. המערכת מאפשרת ניהול מלא של קטלוג ספרים (CRUD) תוך שימוש בטכנולוגיות המעודכנות ביותר.

## טכנולוגיות מפתח
### Frontend (Angular 18)
- **Signals & Computed:** ניהול מצב (State Management) מודרני ואופטימיזציה של הרינדור.
- **Standalone Components:** מבנה אפליקציה מודולרי ללא NgModules.
- **Reactive Forms:** ניהול טפסים עם וולידציה בצד הלקוח.
- **Angular Router:** ניווט בין דפים והעברת פרמטרים (ID).
- **HttpClient:** תקשורת אסינכרונית מול השרת.

### Backend (C# .NET 8)
- **ASP.NET Core Web API:** בניית נקודות קצה (Endpoints) בתקן REST.
- **Controllers:** ניהול לוגיקת השרת והחזרת תשובה בפורמט JSON.
- **CORS:** הגדרת מדיניות גישה המאפשרת תקשורת בין ה-Frontend ל-Backend.

## מבנה הפרויקט
- `src/app/components`: רכיבי הממשק (רשימת ספרים, הוספה/עריכה, פרטי ספר).
- `src/app/services`: שירותים לניהול המידע ותקשורת ה-API.
- `Controllers/`: מחלקות ה-API בשרת ה-C#.
- `Models/`: הגדרת המודלים (Book) בשתי הסביבות.

## דרישות מערכת ומימוש
| דרישה טכנית | אופן המימוש |
| :--- | :--- |
| Signals | שימוש ב-`writable signal` ב-Service לעדכון נתונים בזמן אמת. |
| HTTP CRUD | מימוש מלא של GET, POST, PUT, DELETE מול השרת. |
| Routing | הגדרת נתיבים דינמיים כולל `canActivate` (Guard). |
| Binding | שימוש ב-Property, Event ו-Two-way binding. |
| Directives | שימוש ב-Control Flow החדש (`@for`, `@if`). |

## הוראות הרצה
1. **הפעלת השרת:**
   - נווט לתיקיית השרת בטרמינל.
   - הרץ את הפקודה: `dotnet run`.
   - השרת יפעל בכתובת: `http://localhost:5000` (או כפי שמוגדר ב-launchSettings).

2. **הפעלת האנגולר:**
   - נווט לתיקיית הלקוח בטרמינל.
   - הרץ את הפקודה: `ng serve`.
   - פתח את הדפדפן בכתובת: `http://localhost:4200`.

## הערות אבטחה ופיתוח
- המערכת משתמשת ב-In-Memory Data לצורכי הדמיה.
- בגרסת הייצור יש לחבר מסד נתונים (SQL Server) ולהוסיף מערכת הזדהות (Authentication).

---
**פותח על ידי:** G.Goldberg 
**e-mail** GittyB32@gmail.com
**שנת פיתוח:** 2026