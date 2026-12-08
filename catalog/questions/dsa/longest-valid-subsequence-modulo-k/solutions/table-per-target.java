class Solution {
    public int maximumLength(int[] nums, int k) {
        int best = 0;
        for (int target = 0; target < k; target++) {
            // ends[m]: the longest valid subsequence with this target whose last value leaves remainder m.
            int[] ends = new int[k];
            for (int v : nums) {
                int m = v % k;
                int length = ends[((target - m) % k + k) % k] + 1;
                ends[m] = Math.max(ends[m], length);
            }
            for (int e : ends) best = Math.max(best, e);
        }
        return best;
    }
}
