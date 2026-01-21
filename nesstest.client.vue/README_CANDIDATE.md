# מבחן טכני - Vue 3 User Management System

## הקדמה
זהו מבחן טכני למועמדים לתפקידי פיתוח Frontend. המערכת כוללת ניהול משתמשים עם Vue 3, TypeScript ו-Vite.

## מבנה הפרוייקט
```
src/
├── components/           # רכיבי Vue
│   ├── loader/          # רכיב טעינה
│   └── shared/          # רכיבים משותפים
├── composables/         # לוגיקה לשימוש חוזר
├── views/               # דפי האפליקציה
└── router/              # ניתוב
```

## המשימות לביצוע

### 1. חיבור ל-API (חובה) ⭐
- יש להתחבר לשרת ב: `https://localhost:7154/api/users`
- להוסיף טיפול בשגיאות HTTP
- להציג loader במהלך בקשות רשת

### 2. רשימת משתמשים (חובה) ⭐
בקובץ: `src/views/UserListView.vue`

**צריך ליישם:**
- ✅ טעינת רשימת משתמשים מהשרת
- ✅ חיפוש לפי שם משתמש ותפקיד
- ✅ מיון טבלה לפי עמודות
- ✅ מעבר לעריכת משתמש

**נתונים נדרשים לכל משתמש:**
```typescript
interface User {
  id: string
  name: string
  idNumber: string
  phone: string
  email: string
  position: string
  isActive: boolean
  createdDate: Date
}
```

### 3. עריכת/הוספת משתמש (חובה) ⭐
בקובץ: `src/views/UserUpdateView.vue`

**צריך ליישם:**
- ✅ טעינת נתוני משתמש קיים (במצב עריכה)
- ✅ שמירת משתמש חדש/עדכון קיים
- ✅ וולידציה לטופס:
  - שדות חובה: שם, ת.ז., טלפון, דוא״ל, תפקיד
  - ת.ז. ישראלית תקינה (9 ספרות + ספרת ביקורת)
  - פורמט דוא״ל תקין
  - מספר טלפון ישראלי
- ✅ טעינת רשימת תפקידים מהשרת
- ✅ איפוס סיסמה (במצב עריכה)

### 4. משימות נוספות (רצוי)

#### 4.1 טיפול בשגיאות ⭐⭐
- הצגת הודעות שגיאה ידידותיות למשתמש
- חזרה אוטומטית על בקשות כושלות
- טיפול בשגיאות רשת

#### 4.2 שיפורי UX ⭐⭐
- confirmation dialog למחיקת משתמש
- הודעות הצלחה לפעולות
- מניעת submission כפול
- focus management

#### 4.3 ביצועים ⭐⭐⭐
- lazy loading לרכיבים
- pagination לרשימת משתמשים
- debouncing לחיפוש
- optimistic UI updates

#### 4.4 נגישות ⭐⭐⭐
- keyboard navigation
- ARIA labels
- screen reader support
- high contrast mode

#### 4.5 בדיקות ⭐⭐⭐⭐
- unit tests לcomposables
- component tests לVue components
- e2e tests למסלולים עיקריים

## הערות טכניות

### State Management
- ההעדפה לשימוש ב-composables על פני Pinia
- שמירת state גלובלי רק לנתונים שמשותפים בין רכיבים

### API Endpoints
```
GET    /api/users                    # רשימת משתמשים
GET    /api/users/{id}              # פרטי משתמש
POST   /api/users                   # יצירת משתמש
PUT    /api/users/{id}              # עדכון משתמש
DELETE /api/users/{id}              # מחיקת משתמש
GET    /api/positions               # רשימת תפקידים
POST   /api/users/{id}/reset-password # איפוס סיסמה
```

### TypeScript
- חובה להשתמש ב-strict mode
- להגדיר interfaces מדויקים
- להימנע מ-any

### Vue 3 Best Practices
- שימוש ב-Composition API ו-`<script setup>`
- שימוש ב-`ref()` ו-`reactive()` בצורה מתאימה
- טיפול נכון ב-lifecycle hooks

## איך להתחיל?

1. **התקנת dependencies:**
```bash
npm install
```

2. **הרצת שרת פיתוח:**
```bash
npm run dev
```

3. **הרצת בנייה:**
```bash
npm run build
```

4. **התחלת הפיתוח:**
   - מומלץ להתחיל ב-UserListView עם חיבור בסיסי לAPI
   - לעבור ל-UserUpdateView עם טופס בסיסי
   - להוסיף תכונות מתקדמות בהדרגה

## הערכת המבחן

### קריטריונים (100 נקודות):
- **פונקציונליות בסיסית** (40 נק') - רשימה, חיפוש, CRUD
- **איכות קוד** (25 נק') - קריאות, ארגון, TypeScript
- **UX/UI** (20 נק') - נוחות שימוש, הודעות, loading states
- **הטמעת best practices** (15 נק') - Vue 3, composition API, error handling

### זמן מומלץ: 4-6 שעות

### מה לא להגיש:
- קוד שאינו מקומפל או עם שגיאות
- העתקת קוד מהאינטרנט ללא הבנה
- פתרונות חלקיים ללא הסברים

**בהצלחה! 🚀**