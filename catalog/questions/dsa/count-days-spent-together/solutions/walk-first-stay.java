class Solution {
    private static final int[] MONTH_LENGTHS = {31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31};

    private static int dayNumber(String date) {
        int month = Integer.parseInt(date.substring(0, 2));
        int day = Integer.parseInt(date.substring(3, 5));
        int before = 0;
        for (int m = 0; m < month - 1; m++) before += MONTH_LENGTHS[m];
        int number = before + day;
        return number;
    }

    public int countDaysTogether(String arriveAlice, String leaveAlice, String arriveBob, String leaveBob) {
        int aliceFirst = dayNumber(arriveAlice), aliceLast = dayNumber(leaveAlice);
        int bobFirst = dayNumber(arriveBob), bobLast = dayNumber(leaveBob);
        int shared = 0;
        for (int day = aliceFirst; day <= aliceLast; day++) {
            if (bobFirst <= day && day <= bobLast) shared++;
        }
        return shared;
    }
}
