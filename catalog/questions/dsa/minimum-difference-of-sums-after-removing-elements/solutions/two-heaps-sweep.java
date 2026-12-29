class Solution {
    public long minimumDifference(int[] nums) {
        int n = nums.length / 3;
        // A cut k puts the first k values on its left and the rest on its right, for k from n to 2n.
        // left[k]: sum of the n smallest values before the cut.
        long[] left = new long[2 * n + 1];
        PriorityQueue<Integer> keep = new PriorityQueue<>(Collections.reverseOrder()); // the largest value held is in front
        long low = 0;
        for (int i = 0; i < n; i++) {
            keep.add(nums[i]);
            low += nums[i];
        }
        left[n] = low;
        for (int k = n + 1; k <= 2 * n; k++) {
            int value = nums[k - 1];
            keep.add(value);
            int dropped = keep.poll();
            low += value - dropped;
            left[k] = low;
        }
        // right[k]: sum of the n largest values after the cut.
        long[] right = new long[2 * n + 1];
        PriorityQueue<Integer> big = new PriorityQueue<>(); // the smallest value held is in front
        long high = 0;
        for (int i = 2 * n; i < 3 * n; i++) {
            big.add(nums[i]);
            high += nums[i];
        }
        right[2 * n] = high;
        for (int k = 2 * n - 1; k >= n; k--) {
            int value = nums[k];
            big.add(value);
            int dropped = big.poll();
            high += value - dropped;
            right[k] = high;
        }
        long best = Long.MAX_VALUE;
        for (int k = n; k <= 2 * n; k++) {
            long gap = left[k] - right[k];
            best = Math.min(best, gap);
        }
        return best;
    }
}
