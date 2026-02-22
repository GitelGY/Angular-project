using CommunityShelf.Models;
using Microsoft.AspNetCore.Mvc;

namespace CommunityShelf.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private static List<Book> _books = new List<Book>
        {// 1-50: ילדים, קומיקס ומתח קלאסי
   new Book { Id = 1, Title = "יוסלה מוקיר שבת", Author = "מנחם לוי", IsAvailable = true, Owner = "משפחת לוין", Phonenumber = "050-4123456", Email = "lovin.family@example.com" },
new Book { Id = 2, Title = "כה עשו חכמינו", Author = "יוכבד סגל", IsAvailable = true, Owner = "חני גולדשטיין", Phonenumber = "052-7123456", Email = "hani.goldstein@example.com" },
new Book { Id = 3, Title = "אלף לילה ולילה (קומיקס)", Author = "שי צ'רקא", IsAvailable = false, Owner = "יוסי ברנשטיין", Phonenumber = "054-8123456", Email = "yossi.bernstein@example.com" },
new Book { Id = 4, Title = "המרגל שחזר מהכפור", Author = "מ. ארבל", IsAvailable = true, Owner = "משפחת וייס", Phonenumber = "053-3123456", Email = "weiss.family@example.com" },
new Book { Id = 5, Title = "קשר גורדי", Author = "מ. ארבל", IsAvailable = true, Owner = "אברהם קליין", Phonenumber = "058-6123456", Email = "avraham.klein@example.com" },
new Book { Id = 6, Title = "איסתרק", Author = "מיה קינן", IsAvailable = true, Owner = "משפחת כהן", Phonenumber = "02-6543210", Email = "cohen.family@example.com" },
new Book { Id = 7, Title = "מהללאל", Author = "מיה קינן", IsAvailable = false, Owner = "מרים פרידמן", Phonenumber = "050-9876543", Email = "miriam.f@example.com" },
new Book { Id = 8, Title = "יוזבד", Author = "מיה קינן", IsAvailable = true, Owner = "חיה אדלר", Phonenumber = "052-4445556", Email = "chaya.adler@example.com" },
new Book { Id = 9, Title = "פדהאל", Author = "מיה קינן", IsAvailable = true, Owner = "משפחת שורץ", Phonenumber = "054-2223334", Email = "shwartz.fam@example.com" },
new Book { Id = 10, Title = "ילדים מספרים על עצמם", Author = "חיים ולדר", IsAvailable = true, Owner = "לאה רוזנברג", Phonenumber = "053-8887776", Email = "leah.rozen@example.com" },
new Book { Id = 11, Title = "אנשים מספרים על עצמם", Author = "חיים ולדר", IsAvailable = false, Owner = "משפחת מילר", Phonenumber = "055-1239876", Email = "miller.books@example.com" },
new Book { Id = 12, Title = "מקימי", Author = "נועה ירון דיין", IsAvailable = true, Owner = "שרה ברוך", Phonenumber = "050-1112223", Email = "sara.baruch@example.com" },
new Book { Id = 13, Title = "שירה גאולה", Author = "נועה ירון דיין", IsAvailable = true, Owner = "דינה סלומון", Phonenumber = "052-9998887", Email = "dina.s@example.com" },
new Book { Id = 14, Title = "אלי וגולד המרגלים", Author = "אברהם אוחיון", IsAvailable = true, Owner = "משפחת בן חיים", Phonenumber = "054-5554443", Email = "benhaim.fam@example.com" },
new Book { Id = 15, Title = "חבורת תריג - המשימה לונדון", Author = "מנחם לוי", IsAvailable = false, Owner = "שולי וינשטוק", Phonenumber = "053-7776665", Email = "shuly.w@example.com" },
new Book { Id = 16, Title = "לבד במערכה", Author = "נ. דיקמן", IsAvailable = true, Owner = "יעקב גולדמן", Phonenumber = "058-2221110", Email = "y.goldman@example.com" },
new Book { Id = 17, Title = "מסומן", Author = "יונה ספיר", IsAvailable = true, Owner = "משפחת ארנפלד", Phonenumber = "050-5550001", Email = "arenfeld.f@example.com" },
new Book { Id = 18, Title = "אויב באופק", Author = "יונה ספיר", IsAvailable = false, Owner = "חני לוי", Phonenumber = "052-6663332", Email = "chani.levi@example.com" },
new Book { Id = 19, Title = "השתקפות", Author = "יונה ספיר", IsAvailable = true, Owner = "מרים כץ", Phonenumber = "054-1230009", Email = "miriam.katz@example.com" },
new Book { Id = 20, Title = "סוף הדרך", Author = "ח. גרינבוים", IsAvailable = true, Owner = "משפחת שפירא", Phonenumber = "053-4448881", Email = "shapira.fam@example.com" },
new Book { Id = 21, Title = "צוואה", Author = "ח. גרינבוים", IsAvailable = true, Owner = "ראובן ברנר", Phonenumber = "055-6661114", Email = "reuven.b@example.com" },
new Book { Id = 22, Title = "תיק מקסיקו", Author = "ח. גרינבוים", IsAvailable = false, Owner = "משפחת פרץ", Phonenumber = "050-7772223", Email = "peretz.family@example.com" },
new Book { Id = 23, Title = "בועות", Author = "רותי קפלר", IsAvailable = true, Owner = "לאה ויינר", Phonenumber = "052-8884445", Email = "leah.weiner@example.com" },
new Book { Id = 24, Title = "לחיות עם הזמן", Author = "הרבנית ימימה מזרחי", IsAvailable = true, Owner = "חנה סוקולוב", Phonenumber = "054-9995556", Email = "chana.s@example.com" },
new Book { Id = 25, Title = "שיחות לחיזוק", Author = "הרב אלימלך בידרמן", IsAvailable = true, Owner = "משפחת ברקוביץ", Phonenumber = "053-0001112", Email = "berkovitz.f@example.com" },
new Book { Id = 26, Title = "מסילת ישרים", Author = "הרמח\"ל", IsAvailable = true, Owner = "בית כנסת 'המרכזי'", Phonenumber = "02-1231234", Email = "merkaz.syn@example.com" },
new Book { Id = 27, Title = "פרקי אבות", Author = "חז\"ל", IsAvailable = true, Owner = "מכון מורשה", Phonenumber = "03-4564567", Email = "morasha.inst@example.com" },
new Book { Id = 28, Title = "חובות הלבבות", Author = "רבנו בחיי", IsAvailable = false, Owner = "ישיבת חברון", Phonenumber = "02-9991112", Email = "hevron.yeshiva@example.com" },
new Book { Id = 29, Title = "תהילים - מתיבתא", Author = "מכון עוז והדר", IsAvailable = true, Owner = "משפחת אבוחצירה", Phonenumber = "050-1114447", Email = "abuchatzira@example.com" },
new Book { Id = 30, Title = "ילקוט מעם לועז", Author = "רבי יעקב כולי", IsAvailable = true, Owner = "משפחת ביטון", Phonenumber = "052-2225558", Email = "biton.family@example.com" },
new Book { Id = 31, Title = "מכתב מאליהו", Author = "הרב דסלר", IsAvailable = true, Owner = "משפחת הלוי", Phonenumber = "054-3336669", Email = "halevi.fam@example.com" },
new Book { Id = 32, Title = "בין הקירות", Author = "נחמן גרשונוביץ", IsAvailable = false, Owner = "משפחת אדלשטיין", Phonenumber = "053-4447770", Email = "edelstein.f@example.com" },
new Book { Id = 33, Title = "הבריחה מגטו ורשה", Author = "י. בן אהרון", IsAvailable = true, Owner = "משפחת פרנקל", Phonenumber = "055-5558881", Email = "frenkel.fam@example.com" },
new Book { Id = 34, Title = "המנהרה", Author = "פ. חריף", IsAvailable = true, Owner = "משפחת לוינשטיין", Phonenumber = "050-6669992", Email = "levinstein@example.com" },
new Book { Id = 35, Title = "מנהרת הזמן: רשבי", Author = "נ. זאבי", IsAvailable = false, Owner = "משפחת קנייבסקי", Phonenumber = "052-7770003", Email = "kanievsky.f@example.com" },
new Book { Id = 36, Title = "סיפורי צדיקים לילדים", Author = "אליעזר שטינמן", IsAvailable = true, Owner = "גננת שרה", Phonenumber = "054-8881114", Email = "gan.sara@example.com" },
new Book { Id = 37, Title = "מעשה רב", Author = "הגרא", IsAvailable = true, Owner = "משפחת וולפה", Phonenumber = "053-9992225", Email = "wolpe.fam@example.com" },
new Book { Id = 38, Owner = "כולל אברכים", Author = "מחבר אלמוני", Title = "אורחות צדיקים", IsAvailable = false, Phonenumber = "058-0003336", Email = "kollel.av@example.com" },
new Book { Id = 39, Title = "עלי שור", Author = "הרב וולבה", IsAvailable = true, Owner = "משפחת אברמוביץ", Phonenumber = "050-1114447", Email = "abramovitz@example.com" },
new Book { Id = 40, Title = "שמירת הלשון", Author = "חפץ חיים", IsAvailable = true, Owner = "מרכז שמירת הלשון", Phonenumber = "03-1234567", Email = "shmirat.halashon@example.com" },
new Book { Id = 41, Title = "חפץ חיים על התורה", Author = "החפץ חיים", IsAvailable = true, Owner = "משפחת גרינברג", Phonenumber = "052-2225558", Email = "grinberg.f@example.com" },
new Book { Id = 42, Title = "פניני עין חמד", Author = "הרב שלום ארוש", IsAvailable = false, Owner = "ישיבת 'חוט של חסד'", Phonenumber = "02-5556667", Email = "chut.chesed@example.com" },
new Book { Id = 43, Title = "בגן האמונה", Author = "הרב שלום ארוש", IsAvailable = true, Owner = "משפחת דורון", Phonenumber = "054-3336669", Email = "doron.fam@example.com" },
new Book { Id = 44, Title = "בגן השלום", Author = "הרב שלום ארוש", IsAvailable = true, Owner = "משפחת מלכה", Phonenumber = "053-4447770", Email = "malka.fam@example.com" },
new Book { Id = 45, Title = "בגן החכמה", Author = "הרב שלום ארוש", IsAvailable = false, Owner = "משפחת אזולאי", Phonenumber = "055-5558881", Email = "azulai.f@example.com" },
new Book { Id = 46, Title = "סיפורי מעשיות", Author = "רבי נחמן מברסלב", IsAvailable = true, Owner = "ישיבת ברסלב", Phonenumber = "050-6669992", Email = "breslev.yeshiva@example.com" },
new Book { Id = 47, Title = "ליקוטי מוהרן", Author = "רבי נחמן מברסלב", IsAvailable = true, Owner = "יעקב נחמן", Phonenumber = "052-7770003", Email = "y.nachman@example.com" },
new Book { Id = 48, Title = "אש קודש", Author = "הרבי מפיאסצנה", IsAvailable = false, Owner = "מכון שם עולם", Phonenumber = "054-8881114", Email = "shem.olam@example.com" },
new Book { Id = 49, Title = "סידור קרבן מנחה", Author = "נוסח אשכנז", IsAvailable = true, Owner = "בית כנסת פאג\"י", Phonenumber = "02-1112223", Email = "pagi.syn@example.com" },
new Book { Id = 50, Title = "סידור עבודת השם", Author = "נוסח עדות המזרח", IsAvailable = true, Owner = "בית כנסת היזדים", Phonenumber = "02-3334445", Email = "yizdim.syn@example.com" },
new Book { Id = 51, Title = "מדרש רבה", Author = "חז\"ל", IsAvailable = true, Owner = "ספריית בני תורה", Phonenumber = "03-5551112", Email = "library.bt@example.com" },
new Book { Id = 52, Title = "נחום הקומיקסאי", Author = "נחום אריאלי", IsAvailable = false, Owner = "משפחת בורנשטיין", Phonenumber = "050-1234500", Email = "bornstein.f@example.com" },
new Book { Id = 53, Title = "הגדה של פסח לילדים", Author = "מכון פאר", IsAvailable = true, Owner = "משפחת רייך", Phonenumber = "052-9876540", Email = "reich.fam@example.com" },
new Book { Id = 54, Title = "משנה ברורה", Author = "החפץ חיים", IsAvailable = true, Owner = "בית מדרש עליון", Phonenumber = "02-6123456", Email = "elyon.bm@example.com" },
new Book { Id = 55, Title = "קיצור שולחן ערוך", Author = "הרב גאנצפריד", IsAvailable = false, Owner = "משפחת מוזס", Phonenumber = "054-4123456", Email = "mozes.fam@example.com" },
new Book { Id = 56, Title = "חזון איש", Author = "הרב קרליץ", IsAvailable = true, Owner = "כולל חזו\"א", Phonenumber = "03-6184444", Email = "chazon.ish@example.com" },
new Book { Id = 57, Title = "אילת השחר", Author = "הרב שטיינמן", IsAvailable = true, Owner = "משפחת שפירא", Phonenumber = "053-1112233", Email = "shapira.books@example.com" },
new Book { Id = 58, Title = "שיעורי רבי שמואל", Author = "הרב רוזובסקי", IsAvailable = false, Owner = "ישיבת פוניבז'", Phonenumber = "03-6180000", Email = "ponovizh@example.com" },
new Book { Id = 59, Title = "קובץ שיעורים", Author = "הרב אלחנן וסרמן", IsAvailable = true, Owner = "ישיבת מיר", Phonenumber = "02-5324455", Email = "mir.yeshiva@example.com" },
new Book { Id = 60, Title = "אור החיים הקדוש", Author = "רבי חיים בן עטר", IsAvailable = true, Owner = "משפחת עמאר", Phonenumber = "050-7778889", Email = "amar.family@example.com" },
new Book { Id = 61, Title = "כלי יקר", Author = "רבי שלמה אפרים מלונטשיץ", IsAvailable = true, Owner = "משפחת פרנקל", Phonenumber = "052-3334445", Email = "frenkel.books@example.com" },
new Book { Id = 62, Title = "שפת אמת", Author = "האדמו\"ר מגור", IsAvailable = false, Owner = "בית חסידי גור", Phonenumber = "054-5556667", Email = "gur.chassidut@example.com" },
new Book { Id = 63, Title = "תניא", Author = "בעל התניא", IsAvailable = true, Owner = "בית חב\"ד", Phonenumber = "050-1234770", Email = "chabad.house@example.com" },
new Book { Id = 64, Title = "סיפורי חסידים", Author = "שי עגנון", IsAvailable = true, Owner = "משפחת קורן", Phonenumber = "052-9994441", Email = "koren.fam@example.com" },
new Book { Id = 65, Title = "שבחי הבעשט", Author = "חסידי חב\"ד", IsAvailable = false, Owner = "משפחת שניאורסון", Phonenumber = "058-4443332", Email = "schneerson@example.com" },
new Book { Id = 66, Title = "המהר\"ל מפראג והגולם", Author = "אברהם אוחיון", IsAvailable = true, Owner = "משפחת מילר", Phonenumber = "050-1110009", Email = "miller.fam@example.com" },
new Book { Id = 67, Title = "מרן", Author = "נתנאל ויינר", IsAvailable = true, Owner = "משפחת יוסף", Phonenumber = "052-1212121", Email = "yosef.fam@example.com" },
new Book { Id = 68, Title = "הסטייפלר", Author = "משה סלומון", IsAvailable = false, Owner = "משפחת קנייבסקי", Phonenumber = "054-3332221", Email = "kanievsky.books@example.com" },
new Book { Id = 69, Title = "שירי נעמי שמר לחרדים", Author = "עיבוד חרדי", IsAvailable = true, Owner = "מתנ\"ס קהילתי", Phonenumber = "02-5554443", Email = "matnas.com@example.com" },
new Book { Id = 70, Title = "ממעמקים", Author = "נ. הלפרין", IsAvailable = true, Owner = "משפחת שורץ", Phonenumber = "053-1110002", Email = "shwartz.books@example.com" },
new Book { Id = 71, Title = "סוד הנחש", Author = "מ. ארבל", IsAvailable = true, Owner = "משפחת לוי", Phonenumber = "050-4445556", Email = "levi.books@example.com" },
new Book { Id = 72, Title = "הנעלמים", Author = "נחמן גרשונוביץ", IsAvailable = false, Owner = "משפחת וייסמן", Phonenumber = "052-7778889", Email = "weisman.fam@example.com" },
new Book { Id = 73, Title = "משימה עולמית", Author = "חבורת תריג", IsAvailable = true, Owner = "משפחת כץ", Phonenumber = "054-1112223", Email = "katz.fam@example.com" },
new Book { Id = 74, Title = "מסע לארץ הכוזרים", Author = "אברהם אוחיון", IsAvailable = true, Owner = "משפחת שפירא", Phonenumber = "053-4443332", Email = "shapira.travel@example.com" },
new Book { Id = 75, Title = "המצוד", Author = "יונה ספיר", IsAvailable = false, Owner = "משפחת מילר", Phonenumber = "055-6667778", Email = "miller.m@example.com" },
new Book { Id = 76, Title = "סוכן חשאי", Author = "מ. ארבל", IsAvailable = true, Owner = "משפחת גולדמן", Phonenumber = "050-9998887", Email = "goldman.books@example.com" },
new Book { Id = 77, Title = "עלילת דם", Author = "א. סלומון", IsAvailable = true, Owner = "משפחת אדלר", Phonenumber = "052-1114443", Email = "adler.fam@example.com" },
new Book { Id = 78, Title = "ילדי המערות", Author = "מנחם לוי", IsAvailable = false, Owner = "משפחת ויינר", Phonenumber = "054-2225556", Email = "weiner.f@example.com" },
new Book { Id = 79, Title = "הבריחה ממצרים", Author = "סיפורי המקרא", IsAvailable = true, Owner = "משפחת בן חיים", Phonenumber = "053-3331114", Email = "benhaim.books@example.com" },
new Book { Id = 80, Title = "נח והתיבה", Author = "סיפורי המקרא", IsAvailable = true, Owner = "משפחת כהן", Phonenumber = "058-5554441", Email = "cohen.noah@example.com" },
new Book { Id = 81, Title = "דוד המלך", Author = "סיפורי המקרא", IsAvailable = true, Owner = "משפחת רוזן", Phonenumber = "050-6667778", Email = "rosen.fam@example.com" },
new Book { Id = 82, Title = "שמשון הגיבור", Author = "סיפורי המקרא", IsAvailable = false, Owner = "משפחת פרידמן", Phonenumber = "052-1112223", Email = "friedman.books@example.com" },
new Book { Id = 83, Title = "יונה הנביא", Author = "סיפורי המקרא", IsAvailable = true, Owner = "משפחת קליין", Phonenumber = "054-4445556", Email = "klein.yona@example.com" },
new Book { Id = 84, Title = "עקיבא", Author = "קומיקס היסטורי", IsAvailable = true, Owner = "משפחת ברוך", Phonenumber = "053-7778889", Email = "baruch.f@example.com" },
new Book { Id = 85, Title = "החומות שנפלו", Author = "נ. דיקמן", IsAvailable = false, Owner = "משפחת אבוחצירה", Phonenumber = "055-1112223", Email = "abuchat.books@example.com" },
new Book { Id = 86, Title = "צל בערפל", Author = "ח. אליאב", IsAvailable = true, Owner = "משפחת לוינשטיין", Phonenumber = "050-3334445", Email = "levinstein.f@example.com" },
new Book { Id = 87, Title = "תיק 101", Author = "ח. אליאב", IsAvailable = true, Owner = "משפחת כהן", Phonenumber = "052-6661112", Email = "cohen.case@example.com" },
new Book { Id = 88, Title = "החקירה", Author = "א. מרגלית", IsAvailable = false, Owner = "משפחת שורץ", Phonenumber = "054-9990001", Email = "shwartz.inv@example.com" },
new Book { Id = 89, Title = "שתיקה רועמת", Author = "אסתריקה טראוב", IsAvailable = true, Owner = "משפחת מילר", Phonenumber = "053-1112223", Email = "miller.s@example.com" },
new Book { Id = 90, Title = "בית בובות", Author = "מיה קינן", IsAvailable = true, Owner = "משפחת שפירא", Phonenumber = "058-4441112", Email = "shapira.dolls@example.com" },
new Book { Id = 91, Title = "לב של אמא", Author = "שרה שויבר", IsAvailable = true, Owner = "משפחת לוי", Phonenumber = "050-1112223", Email = "levi.mom@example.com" },
new Book { Id = 92, Title = "שברים בלב", Author = "נחמן גרשונוביץ", IsAvailable = false, Owner = "משפחת וייס", Phonenumber = "052-3334445", Email = "weiss.heart@example.com" },
new Book { Id = 93, Title = "מעגלים", Author = "רותי קפלר", IsAvailable = true, Owner = "משפחת רוזנטל", Phonenumber = "054-5556667", Email = "rosental.f@example.com" },
new Book { Id = 94, Title = "העיתונאי", Author = "ח. גרינבוים", IsAvailable = true, Owner = "משפחת גולדמן", Phonenumber = "053-7778889", Email = "goldman.news@example.com" },
new Book { Id = 95, Title = "פצצה מתקתקת", Author = "מ. ארבל", IsAvailable = false, Owner = "משפחת אדלר", Phonenumber = "055-1110002", Email = "adler.bomb@example.com" },
new Book { Id = 96, Title = "גבורה בלהבות", Author = "נ. דיקמן", IsAvailable = true, Owner = "משפחת לוינשטיין", Phonenumber = "050-6663332", Email = "levinstein.hero@example.com" },
new Book { Id = 97, Title = "החטיפה", Author = "אברהם אוחיון", IsAvailable = true, Owner = "משפחת כהן", Phonenumber = "052-9991114", Email = "cohen.kidnap@example.com" },
new Book { Id = 98, Title = "סיירת המוסד", Author = "חבורת תריג", IsAvailable = false, Owner = "משפחת שורץ", Phonenumber = "054-1114447", Email = "shwartz.mossad@example.com" },
new Book { Id = 99, Title = "במנהרת הזמן עם רבי עקיבא", Author = "נ. זאבי", IsAvailable = true, Owner = "משפחת שפירא", Phonenumber = "053-5558881", Email = "shapira.time@example.com" },
new Book { Id = 100, Title = "אמונה וביטחון", Author = "החזון איש", IsAvailable = true, Owner = "כולל אברכים", Phonenumber = "03-6184444", Email = "chazon.ish.kollel@example.com" },

// 101-200: ספרי מבוגרים, פסיכולוגיה והעצמה
new Book { Id = 101, Title = "תחנות", Author = "מיה קינן", IsAvailable = true, Owner = "משפחת רוזנברג", Phonenumber = "050-1112223", Email = "rozen.stations@example.com" },
new Book { Id = 102, Title = "אחד מאלף", Author = "מיה קינן", IsAvailable = true, Owner = "משפחת גולדשטיין", Phonenumber = "052-3334445", Email = "gold.one@example.com" },
new Book { Id = 103, Title = "לוח חלק", Author = "רותי קפלר", IsAvailable = false, Owner = "משפחת שורץ", Phonenumber = "054-5556667", Email = "shwartz.clean@example.com" },
new Book { Id = 104, Title = "הנורמלי האחרון", Author = "רותי קפלר", IsAvailable = true, Owner = "משפחת מילר", Phonenumber = "053-7778889", Email = "miller.normal@example.com" },
new Book { Id = 105, Title = "לנדאו", Author = "רותי קפלר", IsAvailable = true, Owner = "משפחת לוי", Phonenumber = "055-1110002", Email = "levi.landau@example.com" },
new Book { Id = 106, Title = "מחר יהיה דבש", Author = "ליבי קליין", IsAvailable = true, Owner = "משפחת שפירא", Phonenumber = "050-6663332", Email = "shapira.honey@example.com" },
new Book { Id = 107, Title = "כי אל אשר תלכי", Author = "ליבי קליין", IsAvailable = false, Owner = "משפחת וייס", Phonenumber = "052-9991114", Email = "weiss.go@example.com" },
new Book { Id = 108, Title = "גם כי אלך", Author = "ליבי קליין", IsAvailable = true, Owner = "משפחת כהן", Phonenumber = "054-1114447", Email = "cohen.walk@example.com" },
new Book { Id = 109, Title = "אשא עיני", Author = "ליבי קליין", IsAvailable = true, Owner = "משפחת רוזנטל", Phonenumber = "053-5558881", Email = "rosental.eyes@example.com" },
new Book { Id = 110, Title = "מלחמה על הבית", Author = "יונה ספיר", IsAvailable = true, Owner = "משפחת אדלר", Phonenumber = "058-1112223", Email = "adler.home@example.com" },
new Book { Id = 111, Title = "דו קרב", Author = "יונה ספיר", IsAvailable = false, Owner = "משפחת לוינשטיין", Phonenumber = "050-3334445", Email = "levinstein.duel@example.com" },
new Book { Id = 112, Title = "מרגל להשכרה", Author = "יונה ספיר", IsAvailable = true, Owner = "משפחת שורץ", Phonenumber = "052-6661112", Email = "shwartz.spy@example.com" },
new Book { Id = 113, Title = "שתולים", Author = "יונה ספיר", IsAvailable = true, Owner = "משפחת מילר", Phonenumber = "054-9990001", Email = "miller.planted@example.com" },
new Book { Id = 114, Title = "טווח אפס", Author = "יונה ספיר", IsAvailable = true, Owner = "משפחת גולדשטיין", Phonenumber = "053-1112223", Email = "goldstein.zero@example.com" },
new Book { Id = 115, Title = "תיק דה ליאון", Author = "ח. גרינבוים", IsAvailable = false, Owner = "משפחת וייס", Phonenumber = "055-3334445", Email = "weiss.deleon@example.com" },
new Book { Id = 116, Title = "השתקפות", Author = "נ. דיקמן", IsAvailable = true, Owner = "משפחת רוזנברג", Phonenumber = "050-5556667", Email = "rozen.reflect@example.com" },
new Book { Id = 117, Title = "המפצח", Author = "מ. ארבל", IsAvailable = true, Owner = "משפחת לוי", Phonenumber = "052-7778889", Email = "levi.cracker@example.com" },
new Book { Id = 118, Title = "בלתי הפיך", Author = "מ. ארבל", IsAvailable = false, Owner = "משפחת כהן", Phonenumber = "054-1112223", Email = "cohen.irreversible@example.com" },
new Book { Id = 119, Title = "סיכון מחושב", Author = "א. מרגלית", IsAvailable = true, Owner = "משפחת שפירא", Phonenumber = "053-4443332", Email = "shapira.risk@example.com" },
new Book { Id = 120, Title = "שם זמני", Author = "פ. חריף", IsAvailable = true, Owner = "משפחת מילר", Phonenumber = "058-6667778", Email = "miller.temp@example.com" },
new Book { Id = 121, Title = "המאור הגדול", Author = "משה סלומון", IsAvailable = true, Owner = "משפחת לוי", Phonenumber = "050-9998887", Email = "levi.maor@example.com" },
new Book { Id = 122, Title = "רבי עקיבא", Author = "הרב מרקוס להמן", IsAvailable = true, Owner = "משפחת כהן", Phonenumber = "052-1114443", Email = "cohen.akiva@example.com" },
new Book { Id = 123, Title = "בוסתן ספרדי", Author = "יצחק נבון", IsAvailable = false, Owner = "משפחת שורץ", Phonenumber = "054-2225556", Email = "shwartz.spanish@example.com" },
new Book { Id = 124, Title = "החורבן האחרון", Author = "זאב גלילי", IsAvailable = true, Owner = "משפחת וייס", Phonenumber = "053-3331114", Email = "weiss.destruction@example.com" },
new Book { Id = 125, Title = "בין חומות ורשה", Author = "ח. שפירא", IsAvailable = true, Owner = "משפחת רוזנברג", Phonenumber = "055-5554441", Email = "rozen.warsaw@example.com" },
new Book { Id = 126, Title = "עולם בנוי", Author = "מכון ירושלים", IsAvailable = true, Owner = "משפחת גולדשטיין", Phonenumber = "050-6667778", Email = "goldstein.built@example.com" },
new Book { Id = 127, Title = "גבורה בלהבות", Author = "נ. הלפרין", IsAvailable = false, Owner = "משפחת מילר", Phonenumber = "052-1112223", Email = "miller.hero@example.com" },
new Book { Id = 128, Title = "רציתי לספר לכם", Author = "הרבנית קנייבסקי", IsAvailable = true, Owner = "משפחת שפירא", Phonenumber = "054-4445556", Email = "shapira.tell@example.com" },
new Book { Id = 129, Title = "בית אבא", Author = "הרב שלמה לורינץ", IsAvailable = true, Owner = "משפחת רוזנברג", Phonenumber = "053-7778889", Email = "rozen.abba@example.com" },
new Book { Id = 130, Title = "החפץ חיים", Author = "משה מאיר ישר", IsAvailable = true, Owner = "משפחת לוי", Phonenumber = "058-1112223", Email = "levi.hafetz@example.com" },
new Book { Id = 131, Title = "מכתב מאליהו (חלק א')", Author = "הרב אליהו דסלר", IsAvailable = true, Owner = "ישיבת פוניבז'", Phonenumber = "03-6180000", Email = "ponovizh.letters@example.com" },
new Book { Id = 132, Title = "עלי שור (חלק ב')", Author = "הרב שלמה וולבה", IsAvailable = true, Owner = "כולל אברכים", Phonenumber = "050-3334445", Email = "kollel.shore@example.com" },
new Book { Id = 133, Title = "דרך ה'", Author = "הרמח\"ל", IsAvailable = false, Owner = "ישיבת מיר", Phonenumber = "02-5324455", Email = "mir.derech@example.com" },
new Book { Id = 134, Title = "נפש החיים", Author = "רבי חיים מוולוז'ין", IsAvailable = true, Owner = "משפחת שורץ", Phonenumber = "052-6661112", Email = "shwartz.nefesh@example.com" },
new Book { Id = 135, Title = "בני מחשבה טובה", Author = "האדמו\"ר מפיאסצנה", IsAvailable = true, Owner = "משפחת וייס", Phonenumber = "054-9990001", Email = "weiss.thought@example.com" },
new Book { Id = 136, Title = "אור המזרח", Author = "הרב קוק", IsAvailable = true, Owner = "ישיבת מרכז הרב", Phonenumber = "02-6524444", Email = "merkaz.harav@example.com" },
new Book { Id = 137, Title = "פחד יצחק", Author = "הרב יצחק הוטנר", IsAvailable = false, Owner = "ישיבת רבינו יצחק אלחנן", Phonenumber = "053-1112223", Email = "yitzchak.yeshiva@example.com" },
new Book { Id = 138, Title = "נתיבות שלום", Author = "האדמו\"ר מסלונים", IsAvailable = true, Owner = "בית חסידי סלונים", Phonenumber = "055-3334445", Email = "slonim.chassidut@example.com" },
new Book { Id = 139, Title = "שיחות מוסר", Author = "הרב חיים שמואלביץ", IsAvailable = true, Owner = "ישיבת מיר", Phonenumber = "02-5324455", Email = "mir.musar@example.com" },
new Book { Id = 140, Title = "דעת תבונה", Author = "הרמח\"ל", IsAvailable = true, Owner = "משפחת רוזנברג", Phonenumber = "050-5556667", Email = "rozen.daat@example.com" },
new Book { Id = 141, Title = "סדק", Author = "דבורי רנד", IsAvailable = true, Owner = "משפחת לוי", Phonenumber = "052-7778889", Email = "levi.crack@example.com" },
new Book { Id = 142, Title = "עולם חסר", Author = "דבורי רנד", IsAvailable = false, Owner = "משפחת כהן", Phonenumber = "054-1112223", Email = "cohen.missing@example.com" },
new Book { Id = 143, Title = "תלויה", Author = "דבורי רנד", IsAvailable = true, Owner = "משפחת שפירא", Phonenumber = "053-4443332", Email = "shapira.hung@example.com" },
new Book { Id = 144, Title = "רחוב השומר", Author = "שרה אנשין", IsAvailable = true, Owner = "משפחת מילר", Phonenumber = "058-6667778", Email = "miller.shomer@example.com" },
new Book { Id = 145, Title = "בית שלום", Author = "מ. קיפניס", IsAvailable = true, Owner = "משפחת לוי", Phonenumber = "050-9998887", Email = "levi.shalom@example.com" },
new Book { Id = 146, Title = "קשר דם", Author = "ח. בארט", IsAvailable = false, Owner = "משפחת כהן", Phonenumber = "052-1114443", Email = "cohen.blood@example.com" },
new Book { Id = 147, Title = "מעברים", Author = "נ. מזור", IsAvailable = true, Owner = "משפחת שורץ", Phonenumber = "054-2225556", Email = "shwartz.trans@example.com" },
new Book { Id = 148, Title = "שיקולים מוטעים", Author = "פ. פקשר", IsAvailable = true, Owner = "משפחת וייס", Phonenumber = "053-3331114", Email = "weiss.wrong@example.com" },
new Book { Id = 149, Title = "עלילות משפחה", Author = "א. טננבוים", IsAvailable = true, Owner = "משפחת רוזנברג", Phonenumber = "055-5554441", Email = "rozen.family@example.com" },
new Book { Id = 150, Title = "יום אחד זה יקרה", Author = "ח. פרידמן", IsAvailable = true, Owner = "משפחת גולדשטיין", Phonenumber = "050-6667778", Email = "goldstein.one@example.com" },
new Book { Id = 151, Title = "המנורה", Author = "אברהם אוחיון", IsAvailable = true, Owner = "משפחת מילר", Phonenumber = "052-1112223", Email = "miller.menora@example.com" },
new Book { Id = 152, Title = "זהב בוער", Author = "יונה ספיר", IsAvailable = false, Owner = "משפחת שפירא", Phonenumber = "054-4445556", Email = "shapira.gold@example.com" },
new Book { Id = 153, Title = "מבוך", Author = "ח. אליאב", IsAvailable = true, Owner = "משפחת רוזנברג", Phonenumber = "053-7778889", Email = "rozen.maze@example.com" },
new Book { Id = 154, Title = "עין בעין", Author = "מ. ארבל", IsAvailable = true, Owner = "משפחת לוי", Phonenumber = "058-1112223", Email = "levi.eye@example.com" },
new Book { Id = 155, Title = "ללא מוצא", Author = "נחמן גרשונוביץ", IsAvailable = true, Owner = "משפחת כהן", Phonenumber = "050-3334445", Email = "cohen.exit@example.com" },
new Book { Id = 156, Title = "יומן של יתום", Author = "י. בן אהרון", IsAvailable = false, Owner = "משפחת שורץ", Phonenumber = "052-6661112", Email = "shwartz.diary@example.com" },
new Book { Id = 157, Title = "המסע הארוך", Author = "ש. שוויבר", IsAvailable = true, Owner = "משפחת וייס", Phonenumber = "054-9990001", Email = "weiss.journey@example.com" },
new Book { Id = 158, Title = "אורות בערפל", Author = "נ. דיקמן", IsAvailable = true, Owner = "משפחת מילר", Phonenumber = "053-1112223", Email = "miller.light@example.com" },
new Book { Id = 159, Title = "התערבות", Author = "א. מרגלית", IsAvailable = true, Owner = "משפחת גולדשטיין", Phonenumber = "055-3334445", Email = "goldstein.int@example.com" },
new Book { Id = 160, Title = "גורל אחד", Author = "ח. גרינבוים", IsAvailable = true, Owner = "משפחת רוזנברג", Phonenumber = "050-5556667", Email = "rozen.fate@example.com" },
new Book { Id = 161, Title = "מבעד לחלון", Author = "רותי קפלר", IsAvailable = true, Owner = "משפחת לוי", Phonenumber = "052-7778889", Email = "levi.window@example.com" },
new Book { Id = 162, Title = "סיפור של חיים", Author = "חיים ולדר", IsAvailable = false, Owner = "משפחת כהן", Phonenumber = "054-1112223", Email = "cohen.life@example.com" },
new Book { Id = 163, Title = "מחשבה אחת קדימה", Author = "נחמן גרשונוביץ", IsAvailable = true, Owner = "משפחת שפירא", Phonenumber = "053-4443332", Email = "shapira.thought@example.com" },
new Book { Id = 164, Title = "כחוט השערה", Author = "ח. פריד", IsAvailable = true, Owner = "משפחת מילר", Phonenumber = "058-6667778", Email = "miller.hair@example.com" },
new Book { Id = 165, Title = "עקידת יצחק", Author = "מחשבת ישראל", IsAvailable = true, Owner = "משפחת לוי", Phonenumber = "050-9998887", Email = "levi.isaac@example.com" },
new Book { Id = 166, Title = "בית המקדש", Author = "מכון המקדש", IsAvailable = false, Owner = "משפחת כהן", Phonenumber = "052-1114443", Email = "temple.inst@example.com" },
new Book { Id = 167, Title = "מסע אל עצמי", Author = "ח. קנוהל", IsAvailable = true, Owner = "משפחת שורץ", Phonenumber = "054-2225556", Email = "shwartz.self@example.com" },
new Book { Id = 168, Title = "שידוכים", Author = "א. טננבוים", IsAvailable = true, Owner = "משפחת וייס", Phonenumber = "053-3331114", Email = "weiss.match@example.com" },
new Book { Id = 169, Title = "הבית היהודי", Author = "הרב שמחה כהן", IsAvailable = true, Owner = "משפחת רוזנברג", Phonenumber = "055-5554441", Email = "rozen.home@example.com" },
new Book { Id = 170, Title = "פרקי מחשבה", Author = "הרב שמשון רפאל הירש", IsAvailable = true, Owner = "משפחת גולדשטיין", Phonenumber = "050-6667778", Email = "goldstein.hirsch@example.com" },
new Book { Id = 171, Title = "חורב", Author = "הרב שמשון רפאל הירש", IsAvailable = false, Owner = "משפחת מילר", Phonenumber = "052-1112223", Email = "miller.horev@example.com" },
new Book { Id = 172, Title = "אגרות צפון", Author = "הרב שמשון רפאל הירש", IsAvailable = true, Owner = "משפחת שפירא", Phonenumber = "054-4445556", Email = "shapira.north@example.com" },
new Book { Id = 173, Title = "תומר דבורה", Author = "הרמ\"ק", IsAvailable = true, Owner = "משפחת רוזנברג", Phonenumber = "053-7778889", Email = "rozen.dvora@example.com" },
new Book { Id = 174, Title = "לקראת שבת", Author = "הרב שלמה אבינר", IsAvailable = true, Owner = "משפחת לוי", Phonenumber = "058-1112223", Email = "levi.shabbat@example.com" },
new Book { Id = 175, Title = "פרשה ופשרה", Author = "הרב בנימין לאו", IsAvailable = false, Owner = "משפחת כהן", Phonenumber = "050-3334445", Email = "cohen.parsha@example.com" },
new Book { Id = 176, Title = "חיים של ברכה", Author = "חיים ולדר", IsAvailable = true, Owner = "משפחת שורץ", Phonenumber = "052-6661112", Email = "shwartz.bless@example.com" },
new Book { Id = 177, Title = "אל מול פני המנורה", Author = "מ. וינשטוק", IsAvailable = true, Owner = "משפחת וייס", Phonenumber = "054-9990001", Email = "weiss.menora@example.com" },
new Book { Id = 178, Title = "השומר", Author = "יונה ספיר", IsAvailable = true, Owner = "משפחת מילר", Phonenumber = "053-1112223", Email = "miller.guard@example.com" },
new Book { Id = 179, Title = "זירת הרצח", Author = "מ. ארבל", IsAvailable = false, Owner = "משפחת גולדשטיין", Phonenumber = "055-3334445", Email = "goldstein.scene@example.com" },
new Book { Id = 180, Title = "קשר גורדי", Author = "מ. ארבל", IsAvailable = true, Owner = "משפחת רוזנברג", Phonenumber = "050-5556667", Email = "rozen.gordian@example.com" },
new Book { Id = 181, Title = "הבריחה", Author = "נחמן גרשונוביץ", IsAvailable = true, Owner = "משפחת לוי", Phonenumber = "052-7778889", Email = "levi.escape@example.com" },
new Book { Id = 182, Title = "מסתור", Author = "נ. דיקמן", IsAvailable = true, Owner = "משפחת כהן", Phonenumber = "054-1112223", Email = "cohen.hide@example.com" },
new Book { Id = 183, Title = "המלכודת", Author = "ח. אליאב", IsAvailable = false, Owner = "משפחת שפירא", Phonenumber = "053-4443332", Email = "shapira.trap@example.com" },
new Book { Id = 184, Title = "עיר מקלט", Author = "א. מרגלית", IsAvailable = true, Owner = "משפחת מילר", Phonenumber = "058-6667778", Email = "miller.refuge@example.com" },
new Book { Id = 185, Title = "תחת לחץ", Author = "יונה ספיר", IsAvailable = true, Owner = "משפחת לוי", Phonenumber = "050-9998887", Email = "levi.pressure@example.com" },
new Book { Id = 186, Title = "מה שהיה היה", Author = "היסטוריה", IsAvailable = true, Owner = "משפחת כהן", Phonenumber = "052-1114443", Email = "cohen.history@example.com" },
new Book { Id = 187, Title = "צדק היסטורי", Author = "מ. קינן", IsAvailable = false, Owner = "משפחת שורץ", Phonenumber = "054-2225556", Email = "shwartz.justice@example.com" },
new Book { Id = 188, Title = "תעלומה בקהילה", Author = "ח. בארט", IsAvailable = true, Owner = "משפחת וייס", Phonenumber = "053-3331114", Email = "weiss.mystery@example.com" },
new Book { Id = 189, Title = "הכתב", Author = "א. טננבוים", IsAvailable = true, Owner = "משפחת רוזנברג", Phonenumber = "055-5554441", Email = "rozen.writer@example.com" },
new Book { Id = 190, Title = "מעבר להרי החושך", Author = "מ. קינן", IsAvailable = true, Owner = "משפחת גולדשטיין", Phonenumber = "050-6667778", Email = "goldstein.darkness@example.com" },
new Book { Id = 191, Title = "סודות", Author = "ש. שויבר", IsAvailable = false, Owner = "משפחת מילר", Phonenumber = "052-1112223", Email = "miller.secrets@example.com" },
new Book { Id = 192, Title = "הנדר", Author = "חיים ולדר", IsAvailable = true, Owner = "משפחת שפירא", Phonenumber = "054-4445556", Email = "shapira.vow@example.com" },
new Book { Id = 193, Title = "מקום בלב", Author = "ליבי קליין", IsAvailable = true, Owner = "משפחת רוזנברג", Phonenumber = "053-7778889", Email = "rozen.heart@example.com" },
new Book { Id = 194, Title = "שברים", Author = "דבורי רנד", IsAvailable = true, Owner = "משפחת לוי", Phonenumber = "058-1112223", Email = "levi.broken@example.com" },
new Book { Id = 195, Title = "הזדמנות שנייה", Author = "רותי קפלר", IsAvailable = false, Owner = "משפחת כהן", Phonenumber = "050-3334445", Email = "cohen.second@example.com" },
new Book { Id = 196, Title = "בית ספר לחיים", Author = "חיים ולדר", IsAvailable = true, Owner = "משפחת שורץ", Phonenumber = "052-6661112", Email = "shwartz.school@example.com" },
new Book { Id = 197, Title = "ענני", Author = "ליבי קליין", IsAvailable = true, Owner = "משפחת וייס", Phonenumber = "054-9990001", Email = "weiss.answer@example.com" },
new Book { Id = 198, Title = "השליחות", Author = "אברהם אוחיון", IsAvailable = true, Owner = "משפחת מילר", Phonenumber = "053-1112223", Email = "miller.mission@example.com" },
new Book { Id = 199, Title = "מבצע סודי", Author = "מ. ארבל", IsAvailable = false, Owner = "משפחת גולדשטיין", Phonenumber = "055-3334445", Email = "goldstein.ops@example.com" },
new Book { Id = 200, Title = "אחרית הימים", Author = "מחשבת ישראל", IsAvailable = true, Owner = "משפחת רוזנברג", Phonenumber = "050-5556667", Email = "rozen.end@example.com" },

// 201-219: פסיכולוגיה, טיפול ועיון מעמיק
new Book { Id = 201, Title = "סוד הנפש", Author = "הרב אהרון לוי", IsAvailable = true, Owner = "משפחת לוי", Phonenumber = "052-7778889", Email = "levi.soul@example.com" },
new Book { Id = 202, Title = "במחשבה תחילה", Author = "ד\"ר מרדכי חלמיש", IsAvailable = true, Owner = "משפחת כהן", Phonenumber = "054-1112223", Email = "cohen.thought@example.com" },
new Book { Id = 203, Title = "מקימי - כוחות הנפש", Author = "נועה ירון דיין", IsAvailable = false, Owner = "משפחת שפירא", Phonenumber = "053-4443332", Email = "shapira.power@example.com" },
new Book { Id = 204, Title = "המדריך המלא לשלום בית", Author = "הרב שמחה כהן", IsAvailable = true, Owner = "משפחת מילר", Phonenumber = "058-6667778", Email = "miller.homeguide@example.com" },
new Book { Id = 205, Title = "נתיב לעצמך", Author = "דבורי רנד (טיפולי)", IsAvailable = true, Owner = "משפחת לוי", Phonenumber = "050-9998887", Email = "levi.path@example.com" },
new Book { Id = 206, Title = "להבין את הנפש", Author = "הרב אברהם טברסקי", IsAvailable = true, Owner = "מרכז חוסן", Phonenumber = "02-1112223", Email = "chosen.center@example.com" },
new Book { Id = 207, Title = "על חבל דק", Author = "הרב אברהם טברסקי", IsAvailable = false, Owner = "ישיבת שדרות", Phonenumber = "08-6611111", Email = "sderot.yeshiva@example.com" },
new Book { Id = 208, Title = "להיות אני", Author = "הרב אברהם טברסקי", IsAvailable = true, Owner = "משפחת שורץ", Phonenumber = "054-2225556", Email = "shwartz.t@example.com" },
new Book { Id = 209, Title = "חיוך של ילד", Author = "חיים ולדר", IsAvailable = true, Owner = "משפחת וייס", Phonenumber = "053-3331114", Email = "weiss.child@example.com" },
new Book { Id = 210, Title = "הכוח שבך", Author = "שרה אנשין", IsAvailable = true, Owner = "משפחת רוזנברג", Phonenumber = "055-5554441", Email = "rozen.strength@example.com" },
new Book { Id = 211, Title = "אינטליגנציה רגשית", Author = "ד\"ר אשר פרידמן", IsAvailable = false, Owner = "משפחת גולדשטיין", Phonenumber = "050-6667778", Email = "goldstein.eq@example.com" },
new Book { Id = 212, Title = "לנצח את החרדה", Author = "הרב יצחק פנגר", IsAvailable = true, Owner = "משפחת מילר", Phonenumber = "052-1112223", Email = "miller.win@example.com" },
new Book { Id = 213, Title = "מה שהלב מרגיש", Author = "שרה שויבר", IsAvailable = true, Owner = "משפחת שפירא", Phonenumber = "054-4445556", Email = "shapira.feel@example.com" },
new Book { Id = 214, Title = "לצאת מהדעת", Author = "הרב יצחק פנגר", IsAvailable = true, Owner = "משפחת רוזנברג", Phonenumber = "053-7778889", Email = "rozen.fanger@example.com" },
new Book { Id = 215, Title = "אמנות ההקשבה", Author = "מרים לוי", IsAvailable = false, Owner = "משפחת לוי", Phonenumber = "058-1112223", Email = "levi.listen@example.com" },
new Book { Id = 216, Title = "נפש בנפש", Author = "הרב שלום ארוש", IsAvailable = true, Owner = "משפחת כהן", Phonenumber = "050-3334445", Email = "cohen.soul@example.com" },
new Book { Id = 217, Title = "שיטת 12 הצעדים", Author = "הרב אברהם טברסקי", IsAvailable = true, Owner = "מרכז גמילה", Phonenumber = "03-1234567", Email = "steps.center@example.com" },
new Book { Id = 218, Title = "גבורת הנפש", Author = "הרבנית ימימה מזרחי", IsAvailable = false, Owner = "משפחת שורץ", Phonenumber = "052-6661112", Email = "shwartz.yemima@example.com" },
new Book { Id = 219, Title = "ביחד ולחוד", Author = "הדסה לאו", IsAvailable = true, Owner = "משפחת וייס", Phonenumber = "054-9990001", Email = "weiss.together@example.com" },
    new Book { Id = 220, Title = "הבית היהודי וסודותיו", Author = "הרב ארוש", IsAvailable = true, Owner = "משפחת מילר", Phonenumber = "053-1112223" },
    new Book { Id = 221, Title = "מבוקש", Author = "יונה ספיר", IsAvailable = true, Owner = "משפחת גולדשטיין", Phonenumber = "055-3334445" },
    new Book { Id = 222, Title = "טביעת אצבע", Author = "יונה ספיר", IsAvailable = true, Owner = "משפחת רוזנברג", Phonenumber = "050-5556667" },
    new Book { Id = 223, Title = "סוכן כפול", Author = "מ. ארבל", IsAvailable = false, Owner = "משפחת לוי", Phonenumber = "052-7778889" },
    new Book { Id = 224, Title = "מחיקה", Author = "מ. ארבל", IsAvailable = true, Owner = "משפחת כהן", Phonenumber = "054-1112223" },
    new Book { Id = 225, Title = "צלליות", Author = "ח. גרינבוים", IsAvailable = true, Owner = "משפחת שפירא", Phonenumber = "053-4443332" },
    new Book { Id = 226, Title = "הזדמנות אחרונה", Author = "פ. חריף", IsAvailable = true, Owner = "משפחת מילר", Phonenumber = "058-6667778" },
    new Book { Id = 227, Title = "קו השבר", Author = "נחמן גרשונוביץ", IsAvailable = false, Owner = "משפחת לוי", Phonenumber = "050-9998887" },
    new Book { Id = 228, Title = "תיק קלוז' - חקירה", Author = "א. מרגלית", IsAvailable = true, Owner = "משפחת כהן", Phonenumber = "052-1114443" },
    new Book { Id = 229, Title = "הבריחה מוורשה - זיכרונות", Author = "י. בן אהרון", IsAvailable = true, Owner = "משפחת שורץ", Phonenumber = "054-2225556" },
    new Book { Id = 230, Title = "המסע אל היעד", Author = "אברהם אוחיון", IsAvailable = true, Owner = "משפחת וייס", Phonenumber = "053-3331114" },
    new Book { Id = 231, Title = "איפה את?", Author = "ליבי קליין", IsAvailable = true, Owner = "משפחת רוזנברג", Phonenumber = "055-5554441" },
    new Book { Id = 232, Title = "אל תסתירי", Author = "ליבי קליין", IsAvailable = true, Owner = "משפחת גולדשטיין", Phonenumber = "050-6667778" },
    new Book { Id = 233, Title = "לראות את הטוב", Author = "ליבי קליין", IsAvailable = false, Owner = "משפחת מילר", Phonenumber = "052-1112223" },
    new Book { Id = 234, Title = "הכל יהיה בסדר", Author = "ליבי קליין", IsAvailable = true, Owner = "משפחת שפירא", Phonenumber = "054-4445556" },
    new Book { Id = 235, Title = "עלי כותרת", Author = "רותי קפלר", IsAvailable = true, Owner = "משפחת רוזנברג", Phonenumber = "053-7778889" },
    new Book { Id = 236, Title = "שירת הלב", Author = "רותי קפלר", IsAvailable = true, Owner = "משפחת לוי", Phonenumber = "058-1112223" },
    new Book { Id = 237, Title = "מים גנובים", Author = "דבורי רנד", IsAvailable = false, Owner = "משפחת כהן", Phonenumber = "050-3334445" },
    new Book { Id = 238, Title = "מחוץ למעגל", Author = "דבורי רנד", IsAvailable = true, Owner = "משפחת שורץ", Phonenumber = "052-6661112" },
    new Book { Id = 239, Title = "בין השמשות", Author = "מיה קינן", IsAvailable = true, Owner = "משפחת וייס", Phonenumber = "054-9990001" },
    new Book { Id = 240, Title = "לב של אבן", Author = "נ. דיקמן", IsAvailable = true, Owner = "משפחת מילר", Phonenumber = "053-1112223" },
    new Book { Id = 241, Title = "נתיבות עולם", Author = "מהר\"ל מפראג", IsAvailable = true, Owner = "כולל מהר\"ל", Phonenumber = "02-1234567" },
    new Book { Id = 242, Title = "שמונה קבצים", Author = "הרב קוק", IsAvailable = false, Owner = "ישיבת בית אל", Phonenumber = "02-5554443" },
    new Book { Id = 243, Title = "בינה לעיתים", Author = "הרב יצחק אבוחצירה", IsAvailable = true, Owner = "משפחת אבוחצירה", Phonenumber = "050-1112223" },
    new Book { Id = 244, Title = "מאורות הדף היומי", Author = "הרב שטינמן", IsAvailable = true, Owner = "משפחת שפירא", Phonenumber = "052-3334445" },
    new Book { Id = 245, Title = "לקח טוב", Author = "הרב לקח טוב", IsAvailable = true, Owner = "ישיבת סלבודקה", Phonenumber = "03-6184444" },
    new Book { Id = 246, Title = "עבודת הקודש", Author = "חיד\"א", IsAvailable = false, Owner = "משפחת עזולאי", Phonenumber = "054-5556667" },
    new Book { Id = 247, Title = "תורת חובות הלבבות", Author = "רבנו בחיי", IsAvailable = true, Owner = "ישיבת אור החיים", Phonenumber = "02-1112223" },
    new Book { Id = 248, Title = "מחשבת החסידות", Author = "בעל התניא", IsAvailable = true, Owner = "בית חב\"ד צפת", Phonenumber = "04-6667778" },
    new Book { Id = 249, Title = "אור המצפון", Author = "מכון מוסר", IsAvailable = true, Owner = "ישיבת לומז'ה", Phonenumber = "050-1112223" },
    new Book { Id = 250, Title = "כתבי הרמב\"ן", Author = "רמב\"ן", IsAvailable = true, Owner = "ישיבת הר המור", Phonenumber = "02-6524444" },
    new Book { Id = 251, Title = "מסע אל עולם האמת", Author = "הרב זמיר כהן", IsAvailable = true, Owner = "הידברות", Phonenumber = "03-1234567" },
    new Book { Id = 252, Title = "סודות התורה", Author = "הרב זמיר כהן", IsAvailable = false, Owner = "משפחת כהן", Phonenumber = "050-1112223" },
    new Book { Id = 253, Title = "המהפך", Author = "הרב זמיר כהן", IsAvailable = true, Owner = "משפחת שפירא", Phonenumber = "052-3334445" },
    new Book { Id = 254, Title = "המהפך 2", Author = "הרב זמיר כהן", IsAvailable = true, Owner = "משפחת רוזנברג", Phonenumber = "054-5556667" },
    new Book { Id = 255, Title = "שורשי המצוות", Author = "ספר החינוך", IsAvailable = true, Owner = "ישיבת עטרת ישראל", Phonenumber = "02-1112223" },
    new Book { Id = 256, Title = "מסע לארץ הקודש", Author = "אברהם אוחיון", IsAvailable = false, Owner = "משפחת מילר", Phonenumber = "053-7778889" },
    new Book { Id = 257, Title = "עתיק יומין", Author = "מיה קינן", IsAvailable = true, Owner = "משפחת לוי", Phonenumber = "058-1112223" },
    new Book { Id = 258, Title = "יודע נסתרות", Author = "מ. ארבל", IsAvailable = true, Owner = "משפחת כהן", Phonenumber = "050-3334445" },
    new Book { Id = 259, Title = "תעלומה בערפל", Author = "ח. אליאב", IsAvailable = true, Owner = "משפחת שורץ", Phonenumber = "052-6661112" },
    new Book { Id = 260, Title = "במעגל השנה", Author = "הרב שלמה אבינר", IsAvailable = true, Owner = "ישיבת עטרת כוהנים", Phonenumber = "02-6284444" },
    new Book { Id = 261, Title = "עלינו לשבח", Author = "הרב יצחק זילברשטיין", IsAvailable = true, Owner = "משפחת זילברשטיין", Phonenumber = "03-6181111" },
    new Book { Id = 262, Title = "טובך יביעו", Author = "הרב יצחק זילברשטיין", IsAvailable = false, Owner = "משפחת גולדשטיין", Phonenumber = "054-9990001" },
    new Book { Id = 263, Title = "והגדת", Author = "הרב יעקב גלינסקי", IsAvailable = true, Owner = "משפחת גלינסקי", Phonenumber = "053-1112223" },
    new Book { Id = 264, Title = "לקראת שבת", Author = "הרב שמואל אליהו", IsAvailable = true, Owner = "משפחת אליהו", Phonenumber = "04-6667778" },
    new Book { Id = 265, Title = "שיחות לפרשת השבוע", Author = "הרב נבנצל", IsAvailable = true, Owner = "ישיבת הכותל", Phonenumber = "02-6284444" },
    new Book { Id = 266, Title = "הגדה של פסח", Author = "הרב שרקי", IsAvailable = false, Owner = "מכון מאיר", Phonenumber = "02-6511111" },
    new Book { Id = 267, Title = "בין האורות", Author = "נחמן גרשונוביץ", IsAvailable = true, Owner = "משפחת מילר", Phonenumber = "050-5556667" },
    new Book { Id = 268, Title = "מבצע ברלין", Author = "א. מרגלית", IsAvailable = true, Owner = "משפחת לוי", Phonenumber = "052-7778889" },
    new Book { Id = 269, Title = "חטיפה ביער", Author = "אברהם אוחיון", IsAvailable = true, Owner = "משפחת כהן", Phonenumber = "054-1112223" },
    new Book { Id = 270, Title = "התעלומה", Author = "נ. דיקמן", IsAvailable = true, Owner = "משפחת שפירא", Phonenumber = "053-4443332" },
    new Book { Id = 271, Title = "מסע הנדודים", Author = "ש. שויבר", IsAvailable = false, Owner = "משפחת מילר", Phonenumber = "058-6667778" },
    new Book { Id = 272, Title = "הבית של אמא", Author = "ליבי קליין", IsAvailable = true, Owner = "משפחת רוזנברג", Phonenumber = "050-9998887" },
    new Book { Id = 273, Title = "חיים במתנה", Author = "חיים ולדר", IsAvailable = true, Owner = "משפחת גולדשטיין", Phonenumber = "052-1114443" },
    new Book { Id = 274, Title = "סיפורי אישיות", Author = "חיים ולדר", IsAvailable = true, Owner = "משפחת שורץ", Phonenumber = "054-2225556" },
    new Book { Id = 275, Title = "עצה טובה", Author = "הרב פינקוס", IsAvailable = false, Owner = "משפחת פינקוס", Phonenumber = "08-9911111" },
    new Book { Id = 276, Title = "תפארת שמשון", Author = "הרב פינקוס", IsAvailable = true, Owner = "משפחת לוי", Phonenumber = "053-3331114" },
    new Book { Id = 277, Title = "שערים בתפילה", Author = "הרב פינקוס", IsAvailable = true, Owner = "משפחת כהן", Phonenumber = "055-5554441" },
    new Book { Id = 278, Title = "השקידה", Author = "מכון מורשה", IsAvailable = true, Owner = "כולל פוניבז'", Phonenumber = "03-6180000" },
    new Book { Id = 279, Title = "עיר התורה", Author = "היסטוריה חרדית", IsAvailable = false, Owner = "ספריית בני ברק", Phonenumber = "03-5700000" },
    new Book { Id = 280, Title = "החזון איש בדורו", Author = "ביוגרפיה", IsAvailable = true, Owner = "משפחת קנייבסקי", Phonenumber = "03-6184444" },
    new Book { Id = 281, Title = "מנהיג של דור", Author = "על הרב שטיינמן", IsAvailable = true, Owner = "משפחת שפירא", Phonenumber = "050-6667778" },
    new Book { Id = 282, Title = "גדולי הדורות", Author = "א. סורסקי", IsAvailable = true, Owner = "משפחת רוזנברג", Phonenumber = "052-1112223" },
    new Book { Id = 283, Title = "שולחן ערוך המקוצר", Author = "הרב רצאבי", IsAvailable = false, Owner = "משפחת רצאבי", Phonenumber = "054-4445556" },
    new Book { Id = 284, Title = "פניני הלכה", Author = "הרב אליעזר מלמד", IsAvailable = true, Owner = "ישיבת הר ברכה", Phonenumber = "02-9971111" },
    new Book { Id = 285, Title = "ילקוט יוסף", Author = "הרב יצחק יוסף", IsAvailable = true, Owner = "ישיבת חזון עובדיה", Phonenumber = "02-5551112" },
    new Book { Id = 286, Title = "קיצור הלכות שבת", Author = "הרב פוזן", IsAvailable = true, Owner = "משפחת פוזן", Phonenumber = "053-7778889" },
    new Book { Id = 287, Title = "חידושי רבי עקיבא איגר", Author = "רע\"א", IsAvailable = false, Owner = "ישיבת מיר", Phonenumber = "02-5324455" },
    new Book { Id = 288, Title = "קצות החושן", Author = "בעל הקצות", IsAvailable = true, Owner = "כולל סלבודקה", Phonenumber = "03-6184444" },
    new Book { Id = 289, Title = "נתיבות המשפט", Author = "בעל הנתיבות", IsAvailable = true, Owner = "משפחת שפירא", Phonenumber = "055-1112223" },
    new Book { Id = 290, Title = "שיעורי תורה", Author = "הרב זילבר", IsAvailable = true, Owner = "משפחת זילבר", Phonenumber = "050-3334445" },
    new Book { Id = 291, Title = "הגדרת הנפש", Author = "הרב דסלר", IsAvailable = false, Owner = "משפחת רוזנברג", Phonenumber = "052-6661112" },
    new Book { Id = 292, Title = "עולם המחשבה", Author = "הרב קפלן", IsAvailable = true, Owner = "משפחת גולדשטיין", Phonenumber = "054-9990001" },
    new Book { Id = 293, Title = "מחשבת הלוי", Author = "הרב לוישטיין", IsAvailable = true, Owner = "משפחת מילר", Phonenumber = "053-1112223" },
    new Book { Id = 294, Title = "הדרכות לחיים", Author = "הרב שטינמן", IsAvailable = true, Owner = "משפחת שפירא", Phonenumber = "058-4441112" },
    new Book { Id = 295, Title = "אהבת חסד", Author = "חפץ חיים", IsAvailable = false, Owner = "כולל וילנא", Phonenumber = "02-1112223" },
    new Book { Id = 296, Title = "נצור לשונך", Author = "חפץ חיים", IsAvailable = true, Owner = "מכון שמירת הלשון", Phonenumber = "03-1234567" },
    new Book { Id = 300, Title = "ספר הזיכרון", Author = "הרב שך", IsAvailable = true, Owner = "ישיבת פוניבז'", Phonenumber = "03-6180000" }
};

        [HttpGet]
        public ActionResult<IEnumerable<Book>> Get() => Ok(_books);

        // שליפת ספר ספציפי לפי ID - ישמש אותנו ל-Params באנגולר
        [HttpGet("{id}")]
        public ActionResult<Book> GetById(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book == null) return NotFound();
            return Ok(book);
        }

        // הוסף ספר חדש
        [HttpPost]
        public ActionResult<Book> AddBook([FromBody] Book book)
        {
            if (book == null) return BadRequest("Book cannot be null");

            // קבע ID חדש
            var nextId = _books.Any() ? _books.Max(b => b.Id) + 1 : 1;
            book.Id = nextId;

            _books.Add(book);
            return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
        }

        // עדכן ספר קיים
        [HttpPut("{id}")]
        public ActionResult<Book> UpdateBook(int id, [FromBody] Book book)
        {
            if (book == null) return BadRequest("Book cannot be null");

            var existing = _books.FirstOrDefault(b => b.Id == id);
            if (existing == null) return NotFound($"Book with ID {id} not found");

            existing.Title = book.Title;
            existing.Author = book.Author;
            existing.IsAvailable = book.IsAvailable;
            existing.Owner = book.Owner;
            existing.Phonenumber = book.Phonenumber;
            existing.Email = book.Email;

            return Ok(existing);
        }

        // מחק ספר
        [HttpDelete("{id}")]
        public ActionResult DeleteBook(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book == null) return NotFound($"Book with ID {id} not found");

            _books.Remove(book);
            return NoContent();
        }
    }
}
