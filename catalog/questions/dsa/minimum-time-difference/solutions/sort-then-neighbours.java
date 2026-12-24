import java.util.Arrays;

class Solution {
    public int findMinDifference(String[] timePoints) {
        int n = timePoints.length;
        int[] minutes = new int[n];
        for (int k = 0; k < n; k++) {
            String t = timePoints[k];
            minutes[k] = Integer.parseInt(t.substring(0, 2)) * 60 + Integer.parseInt(t.substring(3));
        }
        Arrays.sort(minutes);
        // The gap across midnight, from the last time of the day back to the first.
        int wrap = minutes[0] + 1440 - minutes[n - 1];
        int best = wrap;
        for (int i = 1; i < n; i++) {
            int previous = minutes[i - 1];
            int current = minutes[i];
            int gap = current - previous;
            best = Math.min(best, gap);
        }
        return best;
    }
}
