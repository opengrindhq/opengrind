class Solution {
    public int minLengthAfterRemovals(int[] nums) {
        int n = nums.length;
        // The array is sorted, so equal values sit side by side.
        int most = 1, run = 1;
        for (int i = 1; i < n; i++) {
            run = nums[i] == nums[i - 1] ? run + 1 : 1;
            most = Math.max(most, run);
        }
        if (2 * most > n) return 2 * most - n;
        return n % 2;
    }
}
