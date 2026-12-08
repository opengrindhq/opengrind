class Solution {
    public int maximumJumps(int[] nums, int target) {
        int n = nums.length;
        int[] jumps = new int[n];
        java.util.Arrays.fill(jumps, -1);
        jumps[0] = 0;
        for (int j = 1; j < n; j++) {
            for (int i = 0; i < j; i++) {
                long gap = (long) nums[j] - nums[i];
                if (jumps[i] >= 0 && Math.abs(gap) <= target) {
                    jumps[j] = Math.max(jumps[j], jumps[i] + 1);
                }
            }
        }
        return jumps[n - 1];
    }
}
