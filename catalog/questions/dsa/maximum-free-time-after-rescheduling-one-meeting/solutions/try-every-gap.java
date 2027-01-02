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

        int best = 0;
        for (int i = 0; i < n; i++) {
            int after = i + 1; // meeting i stands between gap i and gap after
            int length = endTime[i] - startTime[i];
            int room = 0; // the longest gap that does not touch meeting i
            for (int j = 0; j <= n; j++) {
                if (j != i && j != after && free[j] > room) room = free[j];
            }
            int sides = free[i] + free[after];
            int opened = length <= room ? sides + length : sides;
            best = Math.max(best, opened);
        }
        return best;
    }
}
