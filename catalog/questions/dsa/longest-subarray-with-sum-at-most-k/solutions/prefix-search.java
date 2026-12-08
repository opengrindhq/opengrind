class Solution {
    public int longestSubarraySumAtMostK(int[] nums, int k) {
        int best = 0;
        long total = 0;
        long[] values = new long[nums.length + 1];
        int[] starts = new int[nums.length + 1];
        int size = 1;
        for (int end = 1; end <= nums.length; end++) {
            total += nums[end - 1];
            long target = total - k;
            int lo = 0, hi = size;
            while (lo < hi) {
                int mid = (lo + hi) >>> 1;
                if (values[mid] < target) lo = mid + 1; else hi = mid;
            }
            if (lo < size) best = Math.max(best, end - starts[lo]);
            if (total > values[size - 1]) {
                values[size] = total;
                starts[size] = end;
                size++;
            }
        }
        return best;
    }
}
