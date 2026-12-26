class Solution {
    private static final int[] MONTH_DAYS = {31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31};

    public int daysBetweenDates(String date1, String date2) {
        int first = dayNumber(date1);
        int second = dayNumber(date2);
        int gap = Math.abs(second - first);
        return gap;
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
        int leapDays = earlier / 4 - earlier / 100 + earlier / 400;
        int inYears = 365 * earlier + leapDays;
        int inMonths = 0;
        for (int m = 1; m < month; m++) {
            int leapDay = m == 2 && isLeap(year) ? 1 : 0;
            int monthLength = MONTH_DAYS[m - 1] + leapDay;
            inMonths += monthLength;
        }
        int number = inYears + inMonths + day;
        return number;
    }
}
