class Solution {
    public long maxArrayValue(int[] nums) {
        long best = 0;
        for (int last = 0; last < nums.length; last++) {
            long total = nums[last];
            int before = last - 1;
            while (before >= 0 && nums[before] <= total) {
                total += nums[before];
                before--;
            }
            best = Math.max(best, total);
        }
        return best;
    }
}
