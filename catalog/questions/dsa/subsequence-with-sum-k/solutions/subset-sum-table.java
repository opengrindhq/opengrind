class Solution {
    public boolean hasSubsequenceWithSum(int[] nums, int k) {
        boolean[] reachable = new boolean[k + 1];
        reachable[0] = true;
        for (int x : nums) {
            // Go down from k, so each number is used at most once.
            for (int s = k; s >= x; s--) {
                int rest = s - x;
                if (reachable[rest]) reachable[s] = true;
            }
        }
        return reachable[k];
    }
}
