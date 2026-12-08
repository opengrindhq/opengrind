class Solution {
    private static final int[] MONTH_DAYS = {31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31};

    public int daysBetweenDates(String date1, String date2) {
        return Math.abs(dayNumber(date2) - dayNumber(date1));
    }

    private static boolean isLeap(int year) {
        return year % 4 == 0 && (year % 100 != 0 || year % 400 == 0);
    }

    private static int dayNumber(String date) {
        String[] parts = date.split("-");
        int year = Integer.parseInt(parts[0]);
        int month = Integer.parseInt(parts[1]);
        int day = Integer.parseInt(parts[2]);
        int earlier = year - 1;
        int total = 365 * earlier + earlier / 4 - earlier / 100 + earlier / 400;
        for (int m = 1; m < month; m++) {
            total += MONTH_DAYS[m - 1];
            if (m == 2 && isLeap(year)) total++;
        }
        return total + day;
    }
}
