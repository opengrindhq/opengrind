class Solution {
    public int minAlternatingDiff(int[] nums) {
        int diff = 0;
        for (int i = 0; i < nums.length; i++) {
            diff += (i % 2 == 1) ? nums[i] : -nums[i];
        }
        return Math.min(diff, -diff);
    }
}
