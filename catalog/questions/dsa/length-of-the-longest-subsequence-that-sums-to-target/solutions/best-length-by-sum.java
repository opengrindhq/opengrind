class Solution {
    public int lengthOfLongestSubsequence(int[] nums, int target) {
        // best[s] is the most values that add up to s, or -1 when no picks reach s yet.
        int[] best = new int[target + 1];
        Arrays.fill(best, -1);
        best[0] = 0;
        for (int x : nums)
            for (int s = target; s >= x; s--)
                if (best[s - x] >= 0) best[s] = Math.max(best[s], best[s - x] + 1);
        return best[target];
    }
}
