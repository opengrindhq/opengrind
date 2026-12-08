class Solution {
    public long maxIncreasingProduct(int[] nums) {
        long best = nums[0], maxHere = nums[0], minHere = nums[0];
        for (int i = 1; i < nums.length; i++) {
            long x = nums[i];
            if (nums[i] > nums[i - 1]) {
                long a = x, b = maxHere * x, c = minHere * x;
                maxHere = Math.max(a, Math.max(b, c));
                minHere = Math.min(a, Math.min(b, c));
            } else {
                maxHere = minHere = x;
            }
            best = Math.max(best, maxHere);
        }
        return best;
    }
}
