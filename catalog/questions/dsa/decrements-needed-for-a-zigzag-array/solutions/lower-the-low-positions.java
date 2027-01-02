class Solution {
    public int movesToMakeZigzag(int[] nums) {
        int n = nums.length;
        int best = Integer.MAX_VALUE;
        for (int lowStart = 0; lowStart <= 1; lowStart++) {
            int total = 0;
            for (int i = lowStart; i < n; i += 2) {
                int smaller = Integer.MAX_VALUE;
                if (i > 0) smaller = Math.min(smaller, nums[i - 1]);
                if (i + 1 < n) smaller = Math.min(smaller, nums[i + 1]);
                if (smaller != Integer.MAX_VALUE) {
                    int target = smaller - 1;
                    int drop = Math.max(0, nums[i] - target);
                    total += drop;
                }
            }
            best = Math.min(best, total);
        }
        return best;
    }
}
