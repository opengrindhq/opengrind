class Solution {
    public int longestArithSeqLength(int[] nums) {
        int n = nums.length;
        int best = 2;  // any two numbers form a run
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int step = nums[j] - nums[i];
                // Walk forward, taking the first later number that continues the run.
                int last = j;  // position of the last number taken
                int target = nums[last] + step;
                int length = 2;
                for (int k = j + 1; k < n; k++) {
                    if (nums[k] == target) {
                        last = k;
                        target = nums[last] + step;
                        length++;
                    }
                }
                best = Math.max(best, length);
            }
        }
        return best;
    }
}
