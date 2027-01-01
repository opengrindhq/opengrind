class Solution {
    public int minimumCost(int[] nums) {
        int[] rest = Arrays.copyOfRange(nums, 1, nums.length);
        Arrays.sort(rest);
        int total = nums[0] + rest[0] + rest[1];
        return total;
    }
}
