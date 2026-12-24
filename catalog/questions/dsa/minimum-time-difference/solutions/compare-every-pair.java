class Solution {
    public int findMinDifference(String[] timePoints) {
        int n = timePoints.length;
        int[] minutes = new int[n];
        for (int k = 0; k < n; k++) {
            String t = timePoints[k];
            minutes[k] = Integer.parseInt(t.substring(0, 2)) * 60 + Integer.parseInt(t.substring(3));
        }
        int best = 1440;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int direct = Math.abs(minutes[i] - minutes[j]);
                // The other way round the clock crosses midnight.
                int around = 1440 - direct;
                int gap = Math.min(direct, around);
                best = Math.min(best, gap);
            }
        }
        return best;
    }
}
