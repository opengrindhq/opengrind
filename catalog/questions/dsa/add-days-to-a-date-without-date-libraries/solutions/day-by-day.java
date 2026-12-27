class Solution {
    public int[] addDays(int year, int month, int day, int days) {
        for (int i = 0; i < days; i++) {
            day++;
            if (day > monthLength(year, month)) {
                day = 1;
                month++;
                if (month > 12) {
                    month = 1;
                    year++;
                }
            }
        }
        return new int[] {year, month, day};
    }

    private static int monthLength(int y, int m) {
        if (m == 2) {
            boolean leap = y % 4 == 0 && (y % 100 != 0 || y % 400 == 0);
            return leap ? 29 : 28;
        }
        return (m == 4 || m == 6 || m == 9 || m == 11) ? 30 : 31;
    }
}
