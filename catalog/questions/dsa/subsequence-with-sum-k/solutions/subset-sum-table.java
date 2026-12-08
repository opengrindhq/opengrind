class Solution {
    public boolean hasSubsequenceWithSum(int[] nums, int k) {
        boolean[] reachable = new boolean[k + 1];
        reachable[0] = true;
        for (int x : nums) {
            for (int s = k; s >= x; s--) {
                if (reachable[s - x]) reachable[s] = true;
            }
        }
        return reachable[k];
    }
}
