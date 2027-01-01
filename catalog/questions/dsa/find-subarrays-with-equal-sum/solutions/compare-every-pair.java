class Solution {
    public boolean findSubarrays(int[] nums) {
        long[] sums = new long[nums.length - 1];
        for (int i = 0; i < sums.length; i++) {
            sums[i] = (long) nums[i] + nums[i + 1];
        }
        for (int i = 0; i < sums.length; i++) {
            for (int j = i + 1; j < sums.length; j++) {
                if (sums[i] == sums[j]) {
                    return true;
                }
            }
        }
        return false;
    }
}
