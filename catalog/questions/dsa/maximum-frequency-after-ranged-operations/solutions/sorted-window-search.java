class Solution {
    public int maxFrequency(int[] nums, int k, int numOperations) {
        int[] values = nums.clone();
        Arrays.sort(values);

        Set<Long> targets = new HashSet<>();
        for (int v : values) {
            targets.add((long) v - k);
            targets.add((long) v);
            targets.add((long) v + k);
        }

        int best = 0;
        for (long target : targets) {
            int same = upperBound(values, target) - lowerBound(values, target);
            int reachable = upperBound(values, target + k) - lowerBound(values, target - k);
            best = Math.max(best, same + Math.min(numOperations, reachable - same));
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
