class Solution {
    // The times start to end - 1 share one size, the largest need among them.
    private long waste(int[] nums, int start, int end) {
        long size = 0;
        long need = 0;
        for (int t = start; t < end; t++) {
            size = Math.max(size, nums[t]);
            need += nums[t];
        }
        return size * (end - start) - need;
    }

    // Least waste for the times from start on, with this many resizes left.
    private long least(int[] nums, int start, int left) {
        long whole = waste(nums, start, nums.length);
        if (left == 0) return whole;
        long best = whole;
        for (int end = start + 1; end < nums.length; end++) {
            long first = waste(nums, start, end);
            long rest = least(nums, end, left - 1);
            long total = first + rest;
            best = Math.min(best, total);
        }
        return best;
    }

    public int minSpaceWastedKResizing(int[] nums, int k) {
        return (int) least(nums, 0, k);
    }
}
