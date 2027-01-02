class Solution {
    public int maxFreeTime(int eventTime, int[] startTime, int[] endTime) {
        int n = startTime.length;
        // Gap j opens when meeting j - 1 ends and closes when meeting j starts.
        int[] free = new int[n + 1];
        for (int j = 0; j <= n; j++) {
            int gapFrom = j == 0 ? 0 : endTime[j - 1];
            int gapTo = j == n ? eventTime : startTime[j];
            free[j] = gapTo - gapFrom;
        }

        // right[k]: the longest gap to the right of meeting k, leaving out the one that touches it
        int[] right = new int[n];
        for (int k = n - 2; k >= 0; k--) {
            int touching = k + 1, enters = k + 2; // gap touching is beside meeting k, so gap enters is the first that counts
            right[k] = Math.max(right[touching], free[enters]);
        }

        int best = 0;
        int left = 0; // the longest gap to the left of meeting i, leaving out the one that touches it
        for (int i = 0; i < n; i++) {
            int after = i + 1; // meeting i stands between gap i and gap after
            int length = endTime[i] - startTime[i];
            int room = Math.max(left, right[i]);
            int sides = free[i] + free[after];
            int opened = length <= room ? sides + length : sides;
            best = Math.max(best, opened);
            left = Math.max(left, free[i]);
        }
        return best;
    }
}
