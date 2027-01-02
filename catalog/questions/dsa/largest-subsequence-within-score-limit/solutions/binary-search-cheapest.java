class Solution {
    public int longestWithinLimit(int[] values, int limit) {
        int n = values.length;
        int lo = 0, hi = n;
        while (lo < hi) {
            int mid = (lo + hi + 1) / 2;
            // What each position costs when mid of them are chosen.
            long[] costs = new long[n];
            for (int i = 0; i < n; i++) {
                costs[i] = (long) mid * (i + 1) + values[i];
            }
            long[] cheapest = costs.clone();
            Arrays.sort(cheapest);
            cheapest = Arrays.copyOf(cheapest, mid);
            long total = 0;
            for (long cost : cheapest) {
                total += cost;
            }
            if (total <= limit) {
                lo = mid;
            } else {
                hi = mid - 1;
            }
        }
        return lo;
    }
}
