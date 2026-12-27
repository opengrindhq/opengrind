class Solution {
    public int maxRequests(int[] timestamps, int window) {
        int best = 0;
        for (int start : timestamps) {
            int end = start + window;  // the last time this window still covers; at most 2 * 10^9, which fits
            int count = 0;
            for (int t : timestamps) {
                if (start <= t && t <= end) count++;
            }
            best = Math.max(best, count);
        }
        return best;
    }
}
