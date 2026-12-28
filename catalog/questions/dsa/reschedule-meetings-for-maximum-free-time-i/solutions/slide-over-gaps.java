class Solution {
    public int maxFreeTime(int eventTime, int k, int[] startTime, int[] endTime) {
        int n = startTime.length;
        int[] freeFrom = new int[n + 1]; // gap i opens when meeting i - 1 ends; gap 0 opens with the event
        int[] freeTo = new int[n + 1]; // gap i closes when meeting i starts; gap n closes with the event
        for (int i = 0; i < n; i++) {
            freeFrom[i + 1] = endTime[i];
            freeTo[i] = startTime[i];
        }
        freeTo[n] = eventTime;
        int[] gaps = new int[n + 1];
        for (int i = 0; i <= n; i++) gaps[i] = freeTo[i] - freeFrom[i];

        int firstTotal = 0;
        for (int i = 0; i <= k; i++) firstTotal += gaps[i];
        int window = firstTotal;
        int best = firstTotal;
        for (int right = k + 1; right <= n; right++) {
            int out = right - k - 1;
            int entering = gaps[right];
            int leaving = gaps[out];
            window += entering - leaving;
            best = Math.max(best, window);
        }
        return best;
    }
}
