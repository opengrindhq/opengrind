class Solution {
    public int lengthOfLongestSubsequence(int[] nums, int target) {
        // best[s] is the most values that add up to s, or -1 when no picks reach s yet.
        int[] best = new int[target + 1];
        Arrays.fill(best, -1);
        best[0] = 0;
        for (int x : nums) {
            // Go down from target, so x is picked at most once.
            for (int s = target; s >= x; s--) {
                int rest = s - x; // what the values before x must add up to
                if (best[rest] >= 0) best[s] = Math.max(best[s], best[rest] + 1);
            }
        }
        return best[target];
    }
}
