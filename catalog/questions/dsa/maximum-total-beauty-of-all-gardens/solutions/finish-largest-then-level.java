class Solution {
    public long maximumBeauty(int[] flowers, long newFlowers, int target, int full, int partial) {
        int[] sorted = flowers.clone();
        Arrays.sort(sorted);
        int n = sorted.length;
        if (sorted[0] >= target) return (long) n * full;
        long[] prefix = new long[n + 1];
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + sorted[i];
        long best = 0, costComplete = 0;
        for (int c = 0; c <= n; c++) {
            if (c > 0) costComplete += Math.max(0L, (long) target - sorted[n - c]);
            if (costComplete > newFlowers) break;
            if (c == n) {
                long score = (long) n * full;
                best = Math.max(best, score);
                break;
            }
            long budget = newFlowers - costComplete;
            int rest = n - c;
            long low = sorted[0], high = target - 1;
            while (low < high) {
                long mid = (low + high + 1) / 2;
                int cnt = Math.min(rest, countBelow(sorted, mid));
                long cost = mid * cnt - prefix[cnt];
                if (cost <= budget) {
                    low = mid;
                } else {
                    high = mid - 1;
                }
            }
            long score = (long) c * full + low * partial;
            best = Math.max(best, score);
        }
        return best;
    }

    private int countBelow(int[] sorted, long value) {
        int lo = 0, hi = sorted.length;
        while (lo < hi) {
            int middle = (lo + hi) >>> 1;
            if (sorted[middle] < value) {
                lo = middle + 1;
            } else {
                hi = middle;
            }
        }
        return lo;
    }
}
