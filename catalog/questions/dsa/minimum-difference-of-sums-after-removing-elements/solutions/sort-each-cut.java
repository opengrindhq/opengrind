class Solution {
    public long minimumDifference(int[] nums) {
        int n = nums.length / 3;
        long best = Long.MAX_VALUE;
        // A cut k puts the first k values on its left and the rest on its right. Each side needs n values.
        for (int k = n; k <= 2 * n; k++) {
            int[] small = Arrays.copyOfRange(nums, 0, k);
            int[] large = Arrays.copyOfRange(nums, k, nums.length);
            Arrays.sort(small);
            Arrays.sort(large);
            long low = 0;
            long high = 0;
            for (int i = 0; i < n; i++) {
                low += small[i];
                high += large[large.length - 1 - i];
            }
            long gap = low - high;
            best = Math.min(best, gap);
        }
        return best;
    }
}
