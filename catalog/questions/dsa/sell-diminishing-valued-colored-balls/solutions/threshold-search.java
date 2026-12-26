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
            long above = ballsAbove(values, suffix, mid);
            if (above <= orders) hi = mid;
            else lo = mid + 1;
        }
        long threshold = lo;

        long total = 0, sold = 0;
        for (long v : values) {
            if (v > threshold) {
                long first = threshold + 1;  // this colour sells the prices first through v
                long count = v - threshold;
                long series = (first + v) * count / 2;
                total += series;
                sold += count;
            }
        }
        long rest = orders - sold;
        total += rest * threshold;  // the rest sell at the threshold price
        return (int) (total % 1000000007L);
    }

    // Balls priced above t: every ball of the colours with more than t, minus the t cheapest of each.
    private long ballsAbove(long[] values, long[] suffix, long t) {
        int m = values.length;
        int lo = 0, hi = m;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (values[mid] <= t) lo = mid + 1;
            else hi = mid;
        }
        int i = lo;  // the first colour with more than t balls
        long whole = suffix[i];
        long cheap = t * (m - i);
        long over = whole - cheap;
        return over;
    }
}
