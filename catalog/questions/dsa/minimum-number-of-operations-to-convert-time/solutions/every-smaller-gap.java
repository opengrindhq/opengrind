class Solution {
    public int convertTime(String current, String correct) {
        int gap = toMinutes(correct) - toMinutes(current);
        int[] fewest = new int[gap + 1]; // fewest[t]: the fewest operations that cover t minutes
        for (int total = 1; total <= gap; total++) {
            int best = fewest[total - 1] + 1; // a step of 1 always fits
            for (int step : new int[] {5, 15, 60}) {
                if (step <= total) {
                    best = Math.min(best, fewest[total - step] + 1);
                }
            }
            fewest[total] = best;
        }
        return fewest[gap];
    }

    private int toMinutes(String clock) {
        return Integer.parseInt(clock.substring(0, 2)) * 60 + Integer.parseInt(clock.substring(3, 5));
    }
}
