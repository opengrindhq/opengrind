class Solution {
    public int convertTime(String current, String correct) {
        int gap = toMinutes(correct) - toMinutes(current);
        int operations = 0;
        for (int step : new int[] {60, 15, 5, 1}) {
            operations += gap / step;
            gap %= step;
        }
        return operations;
    }

    private int toMinutes(String clock) {
        return Integer.parseInt(clock.substring(0, 2)) * 60 + Integer.parseInt(clock.substring(3, 5));
    }
}
