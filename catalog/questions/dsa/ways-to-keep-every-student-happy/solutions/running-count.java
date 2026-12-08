class Solution {
    public int countWays(int[] nums) {
        int n = nums.length;
        int[] freq = new int[n + 1];
        for (int x : nums) {
            freq[x]++;
        }
        int ways = 0, below = 0;
        for (int k = 0; k <= n; k++) {
            if (freq[k] == 0 && below == k) {
                ways++;
            }
            below += freq[k];
        }
        return ways;
    }
}
