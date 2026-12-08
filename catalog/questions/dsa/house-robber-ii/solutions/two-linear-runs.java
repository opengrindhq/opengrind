class Solution {
    public int rob(int[] nums) {
        if (nums.length == 1) {
            return nums[0];
        }
        return Math.max(lineMax(nums, 1, nums.length), lineMax(nums, 0, nums.length - 1));
    }

    private int lineMax(int[] nums, int from, int to) {
        int take = 0;
        int skip = 0;
        for (int i = from; i < to; i++) {
            int nextTake = skip + nums[i];
            skip = Math.max(skip, take);
            take = nextTake;
        }
        return Math.max(take, skip);
    }
}
