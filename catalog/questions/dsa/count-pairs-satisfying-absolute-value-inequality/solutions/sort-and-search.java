class Solution {
    public long countPairs(int[] nums) {
        long[] sizes = new long[nums.length];
        for (int i = 0; i < nums.length; i++) sizes[i] = Math.abs((long) nums[i]);
        Arrays.sort(sizes);
        long total = 0;
        for (int i = 0; i < sizes.length; i++) {
            long limit = 2 * sizes[i];
            int end = upperBound(sizes, limit);
            int passing = end - i - 1;
            total += passing;
        }
        return total;
    }

    private int upperBound(long[] sizes, long limit) {
        int lo = 0, hi = sizes.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (sizes[mid] <= limit) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}
