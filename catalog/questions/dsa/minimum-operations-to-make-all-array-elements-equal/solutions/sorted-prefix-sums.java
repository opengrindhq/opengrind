class Solution {
    public long[] minOperations(int[] nums, int[] queries) {
        int n = nums.length;
        long[] values = new long[n];
        for (int i = 0; i < n; i++) values[i] = nums[i];
        Arrays.sort(values);
        long[] prefix = new long[n + 1];
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + values[i];
        long total = prefix[n];
        long[] answers = new long[queries.length];
        for (int j = 0; j < queries.length; j++) {
            long target = queries[j];
            int k = countAtMost(values, target);
            long below = target * k - prefix[k];
            long above = (total - prefix[k]) - target * (n - k);
            answers[j] = below + above;
        }
        return answers;
    }

    private static int countAtMost(long[] sorted, long target) {
        int lo = 0, hi = sorted.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (sorted[mid] <= target) lo = mid + 1; else hi = mid;
        }
        return lo;
    }
}
