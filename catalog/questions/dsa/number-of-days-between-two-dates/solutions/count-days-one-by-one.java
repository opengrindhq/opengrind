class Solution {
    public int daysBetweenDates(String date1, String date2) {
        // Zero-padded dates in this form sort in calendar order.
        boolean inOrder = date1.compareTo(date2) <= 0;
        String start = inOrder ? date1 : date2;
        String end = inOrder ? date2 : date1;
        String[] parts = start.split("-");
        int year = Integer.parseInt(parts[0]);
        int month = Integer.parseInt(parts[1]);
        int day = Integer.parseInt(parts[2]);
        String today = start;
        int steps = 0;
        while (!today.equals(end)) {
            day++;
            if (day > daysInMonth(year, month)) {
                day = 1;
                month++;
                if (month > 12) {
                    month = 1;
                    year++;
                }
            }
            today = dateText(year, month, day);
            steps++;
        }
        return steps;
    }

    private static boolean isLeap(int year) {
        return year % 4 == 0 && (year % 100 != 0 || year % 400 == 0);
    }

    private static int daysInMonth(int year, int month) {
        if (month == 2) return isLeap(year) ? 29 : 28;
        return month == 4 || month == 6 || month == 9 || month == 11 ? 30 : 31;
    }

    private static String dateText(int year, int month, int day) {
        return year + (month < 10 ? "-0" : "-") + month + (day < 10 ? "-0" : "-") + day;
    }
}
