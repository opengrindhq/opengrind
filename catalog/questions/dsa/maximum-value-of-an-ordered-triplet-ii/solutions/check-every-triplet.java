class Solution {
    public long maximumTripletValue(int[] nums) {
        long best = 0;
        int n = nums.length;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                for (int k = j + 1; k < n; k++) {
                    long value = (long) (nums[i] - nums[j]) * nums[k];
                    best = Math.max(best, value);
                }
            }
        }
        return best;
    }
}
