class Solution {
    public int maxProfit(int[] inventory, int orders) {
        long[] values = new long[inventory.length];
        for (int i = 0; i < values.length; i++) values[i] = inventory[i];
        Arrays.sort(values);
        int m = values.length;
        long[] suffix = new long[m + 1];  // suffix[i] is the sum of values[i:]
        for (int i = m - 1; i >= 0; i--) suffix[i] = suffix[i + 1] + values[i];

        long lo = 0, hi = values[m - 1];
        while (lo < hi) {
            long mid = (lo + hi) / 2;
            if (ballsAbove(values, suffix, mid) <= orders) hi = mid;
            else lo = mid + 1;
        }
        long threshold = lo;

        long total = 0, sold = 0;
        for (long v : values) {
            if (v > threshold) {
                long count = v - threshold;
                total += (v + threshold + 1) * count / 2;
                sold += count;
            }
        }
        total += (orders - sold) * threshold;
        return (int) (total % 1000000007L);
    }

    private long ballsAbove(long[] values, long[] suffix, long t) {
        int lo = 0, hi = values.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (values[mid] <= t) lo = mid + 1;
            else hi = mid;
        }
        return suffix[lo] - t * (values.length - lo);
    }
}
