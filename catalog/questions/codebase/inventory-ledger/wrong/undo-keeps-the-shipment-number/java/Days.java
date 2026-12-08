/**
 * Days as the warehouse writes them: YYYY-MM-DD, such as 2027-03-09.
 *
 * Written that way, with the zeros, two days compare as text in the same order as on the calendar.
 */
class Days {
    private Days() {
    }

    /** Whether the text is a real day written YYYY-MM-DD. */
    static boolean isDay(String text) {
        if (text.length() != 10 || text.charAt(4) != '-' || text.charAt(7) != '-') return false;
        String year = text.substring(0, 4), month = text.substring(5, 7), day = text.substring(8);
        if (!digits(year) || !digits(month) || !digits(day)) return false;
        int m = Integer.parseInt(month), d = Integer.parseInt(day);
        return 1 <= m && m <= 12 && 1 <= d && d <= daysInMonth(Integer.parseInt(year), m);
    }

    static int daysInMonth(int year, int month) {
        if (month == 2) return year % 4 == 0 && (year % 100 != 0 || year % 400 == 0) ? 29 : 28;
        return month == 4 || month == 6 || month == 9 || month == 11 ? 30 : 31;
    }

    private static boolean digits(String text) {
        for (int i = 0; i < text.length(); i++) {
            if (text.charAt(i) < '0' || text.charAt(i) > '9') return false;
        }
        return true;
    }
}
