class Solution {
    public int maxAscendingSum(int[] nums) {
        int n = nums.length;
        int best = 0;
        for (int start = 0; start < n; start++) {
            for (int end = start; end < n; end++) {
                boolean rising = true;
                for (int k = start; k < end && rising; k++) {
                    rising = nums[k] < nums[k + 1];
                }
                if (rising) {
                    int total = 0;
                    for (int k = start; k <= end; k++) {
                        total += nums[k];
                    }
                    best = Math.max(best, total);
                }
            }
        }
        return best;
    }
}
