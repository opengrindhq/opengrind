class Solution {
    public int movesToMakeZigzag(int[] nums) {
        int n = nums.length;
        int best = Integer.MAX_VALUE;
        for (int lowStart = 0; lowStart <= 1; lowStart++) {
            int total = 0;
            for (int i = lowStart; i < n; i += 2) {
                int smallest = Integer.MAX_VALUE;
                if (i > 0) smallest = Math.min(smallest, nums[i - 1]);
                if (i + 1 < n) smallest = Math.min(smallest, nums[i + 1]);
                if (smallest != Integer.MAX_VALUE) {
                    total += Math.max(0, nums[i] - (smallest - 1));
                }
            }
            best = Math.min(best, total);
        }
        return best;
    }
}
