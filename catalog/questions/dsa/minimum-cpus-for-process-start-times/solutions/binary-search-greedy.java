class Solution {
    public int minCpus(long[] starts, long duration) {
        long[] order = starts.clone();
        Arrays.sort(order);
        int n = order.length;
        long target = order[n - 1] + duration;
        int lo = 1, hi = n;
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            if (fits(order, mid, duration, target)) {
                hi = mid;
            } else {
                lo = mid + 1;
            }
        }
        return lo;
    }

    private boolean fits(long[] order, int k, long duration, long target) {
        long[] finish = new long[order.length];
        for (int i = 0; i < order.length; i++) {
            long free = i >= k ? finish[i - k] : 0;
            finish[i] = Math.max(order[i], free) + duration;
        }
        return finish[order.length - 1] <= target;
    }
}
