class Solution {
    public long minimumDifference(int[] nums) {
        int n = nums.length / 3;
        long[] left = new long[2 * n + 1];
        PriorityQueue<Integer> keep = new PriorityQueue<>(Collections.reverseOrder());
        long total = 0;
        for (int i = 0; i < n; i++) {
            keep.add(nums[i]);
            total += nums[i];
        }
        left[n] = total;
        for (int k = n; k < 2 * n; k++) {
            keep.add(nums[k]);
            total += nums[k] - keep.poll();
            left[k + 1] = total;
        }
        long[] right = new long[2 * n + 1];
        PriorityQueue<Integer> big = new PriorityQueue<>();
        total = 0;
        for (int i = 2 * n; i < 3 * n; i++) {
            big.add(nums[i]);
            total += nums[i];
        }
        right[2 * n] = total;
        for (int k = 2 * n - 1; k >= n; k--) {
            big.add(nums[k]);
            total += nums[k] - big.poll();
            right[k] = total;
        }
        long best = Long.MAX_VALUE;
        for (int k = n; k <= 2 * n; k++) best = Math.min(best, left[k] - right[k]);
        return best;
    }
}
