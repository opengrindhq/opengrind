class Solution {
    public int longestMonotonicSubarray(int[] nums) {
        int best = 1, climb = 1, drop = 1;
        for (int i = 1; i < nums.length; i++) {
            int before = nums[i - 1], now = nums[i];
            if (now > before) {
                climb++;
                drop = 1;
            } else if (now < before) {
                drop++;
                climb = 1;
            } else {
                climb = 1;
                drop = 1;
            }
            best = Math.max(best, Math.max(climb, drop));
        }
        return best;
    }
}
