class Solution {
    public long zeroFilledSubarray(int[] nums) {
        int n = nums.length;
        long ans = 0;
        for (int i = 0; i < n; i++) {
            long found = 0;
            for (int j = i; j < n; j++) {
                if (nums[j] != 0) {
                    break;
                }
                found++;
            }
            ans += found;
        }
        return ans;
    }
}
