class Solution {
    public int minChanges(int[] nums, int k) {
        int n = nums.length;
        int pairs = n / 2;
        int[] reachCount = new int[k + 1];
        int[] gapCount = new int[k + 1];
        for (int i = 0; i < pairs; i++) {
            int low = Math.min(nums[i], nums[n - 1 - i]);
            int high = Math.max(nums[i], nums[n - 1 - i]);
            reachCount[Math.max(high, k - low)]++;
            gapCount[high - low]++;
        }
        int best = 2 * pairs;
        int reachable = 0;
        for (int x = k; x >= 0; x--) {
            reachable += reachCount[x];
            best = Math.min(best, 2 * pairs - reachable - gapCount[x]);
        }
        return best;
    }
}
