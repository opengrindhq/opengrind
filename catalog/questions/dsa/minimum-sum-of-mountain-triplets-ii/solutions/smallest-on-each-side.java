class Solution {
    public int minimumSum(int[] nums) {
        int n = nums.length;
        int none = Integer.MAX_VALUE;
        int[] smallestAfter = new int[n + 1];
        Arrays.fill(smallestAfter, none);
        for (int k = n - 1; k >= 0; k--) {
            smallestAfter[k] = Math.min(nums[k], smallestAfter[k + 1]);
        }
        int best = none, smallestBefore = none;
        for (int j = 0; j < n; j++) {
            if (smallestBefore < nums[j] && smallestAfter[j + 1] < nums[j]) {
                best = Math.min(best, smallestBefore + nums[j] + smallestAfter[j + 1]);
            }
            smallestBefore = Math.min(smallestBefore, nums[j]);
        }
        return best == none ? -1 : best;
    }
}
