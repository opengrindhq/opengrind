class Solution {
    public int convertTime(String current, String correct) {
        int gap = toMinutes(correct) - toMinutes(current);
        int left = gap;
        int operations = 0;
        for (int step : new int[] {60, 15, 5, 1}) {
            int count = left / step; // as many of this size as fit
            operations += count;
            left %= step; // less than one step of this size remains
        }
        return operations;
    }

    private int toMinutes(String clock) {
        return Integer.parseInt(clock.substring(0, 2)) * 60 + Integer.parseInt(clock.substring(3, 5));
    }
}
