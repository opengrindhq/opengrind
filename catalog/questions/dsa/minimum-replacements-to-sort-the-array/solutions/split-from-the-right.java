class Solution {
    public long minimumReplacement(int[] nums) {
        long ops = 0;
        long limit = nums[nums.length - 1];
        for (int i = nums.length - 2; i >= 0; i--) {
            long x = nums[i];
            if (x <= limit) {
                limit = x;
            } else {
                long parts = (x + limit - 1) / limit;
                ops += parts - 1;
                limit = x / parts;
            }
        }
        return ops;
    }
}
