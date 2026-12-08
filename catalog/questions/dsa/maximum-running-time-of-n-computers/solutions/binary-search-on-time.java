class Solution {
    public long maxRunTime(int n, int[] batteries) {
        long total = 0;
        for (int b : batteries) total += b;
        long lo = 0, hi = total / n;
        while (lo < hi) {
            long mid = (lo + hi + 1) / 2;
            long usable = 0;
            for (int b : batteries) usable += Math.min((long) b, mid);
            if (usable >= n * mid) lo = mid;
            else hi = mid - 1;
        }
        return lo;
    }
}
