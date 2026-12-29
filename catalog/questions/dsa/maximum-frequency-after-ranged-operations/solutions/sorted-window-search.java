class Solution {
    public int maxFrequency(int[] nums, int k, int numOperations) {
        int[] values = nums.clone();
        Arrays.sort(values);

        // Each number, and the lowest and highest value it can be moved to.
        Set<Long> targets = new HashSet<>();
        for (int v : values) {
            targets.add((long) v - k);
            targets.add((long) v);
            targets.add((long) v + k);
        }

        int best = 0;
        for (long target : targets) {
            long low = target - k, high = target + k;
            int first = lowerBound(values, low); // where the values in reach begin
            int past = upperBound(values, high); // just after the last value in reach
            int reachable = past - first;
            int same = upperBound(values, target) - lowerBound(values, target);
            int moved = Math.min(numOperations, reachable - same);
            int total = same + moved;
            best = Math.max(best, total);
        }
        return best;
    }

    // First index whose value is at least x.
    private static int lowerBound(int[] values, long x) {
        int lo = 0, hi = values.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (values[mid] < x) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }

    // First index whose value is greater than x.
    private static int upperBound(int[] values, long x) {
        int lo = 0, hi = values.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (values[mid] <= x) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}
