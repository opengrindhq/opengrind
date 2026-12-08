class Solution {
    private static final int[] MONTH_LENGTHS = {31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31};

    private static int dayNumber(String date) {
        int month = Integer.parseInt(date.substring(0, 2));
        int day = Integer.parseInt(date.substring(3, 5));
        int total = day;
        for (int m = 0; m < month - 1; m++) total += MONTH_LENGTHS[m];
        return total;
    }

    public int countDaysTogether(String arriveAlice, String leaveAlice, String arriveBob, String leaveBob) {
        int first = Math.max(dayNumber(arriveAlice), dayNumber(arriveBob));
        int last = Math.min(dayNumber(leaveAlice), dayNumber(leaveBob));
        return Math.max(0, last - first + 1);
    }
}
