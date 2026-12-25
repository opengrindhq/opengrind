class Solution {
    public long minimumReplacement(int[] nums) {
        long ops = 0;
        long limit = nums[nums.length - 1];
        for (int i = nums.length - 2; i >= 0; i--) {
            long x = nums[i];
            if (x <= limit) {
                limit = x;
            } else {
                // The fewest pieces that each fit under the limit: x / limit, rounded up.
                long parts = (x + limit - 1) / limit;
                long cuts = parts - 1;
                ops += cuts;
                // Cut evenly, so the smallest piece is as large as it can be.
                limit = x / parts;
            }
        }
        return ops;
    }
}
