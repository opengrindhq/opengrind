class Solution {
    public long countPairs(int[] nums) {
        long[] sizes = new long[nums.length];
        for (int i = 0; i < nums.length; i++) sizes[i] = Math.abs((long) nums[i]);
        Arrays.sort(sizes);
        long total = 0;
        for (int i = 0; i < sizes.length; i++) {
            int end = upperBound(sizes, 2 * sizes[i]);
            total += end - i - 1;
        }
        return total;
    }

    private int upperBound(long[] a, long key) {
        int lo = 0, hi = a.length;
        while (lo < hi) {
            int mid = (lo + hi) >>> 1;
            if (a[mid] <= key) lo = mid + 1;
            else hi = mid;
        }
        return lo;
    }
}
