class Solution {
    public long xorLengthSum(int[] nums) {
        long total = 0;
        int n = nums.length;
        for (int left = 0; left < n; left++) {
            int running = 0;
            for (int right = left; right < n; right++) {
                running ^= nums[right];
                int length = right - left + 1;
                int added = running * length;
                total += added;
            }
        }
        return total;
    }
}
