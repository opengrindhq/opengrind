class Solution {
    public long maxPower(int[] stations, int r, int k) {
        int n = stations.length;
        long[] prefix = new long[n + 1];
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + stations[i];
        long[] power = new long[n];
        long weakest = Long.MAX_VALUE;
        for (int i = 0; i < n; i++) {
            power[i] = prefix[Math.min(n, i + r + 1)] - prefix[Math.max(0, i - r)];
            weakest = Math.min(weakest, power[i]);
        }
        long lo = weakest, hi = weakest + k;
        while (lo < hi) {
            long mid = (lo + hi + 1) / 2;
            if (enough(mid, power, r, k)) lo = mid;
            else hi = mid - 1;
        }
        return lo;
    }

    // Can k stations lift every city to target? Missing stations go as far right as they reach.
    private static boolean enough(long target, long[] power, int r, int k) {
        int n = power.length;
        long[] added = new long[n + 1];
        long extra = 0, used = 0;
        for (int i = 0; i < n; i++) {
            extra += added[i];
            long shortBy = target - power[i] - extra;
            if (shortBy > 0) {
                used += shortBy;
                if (used > k) return false;
                extra += shortBy;
                added[Math.min(n, i + 2 * r + 1)] -= shortBy;
            }
        }
        return true;
    }
}
