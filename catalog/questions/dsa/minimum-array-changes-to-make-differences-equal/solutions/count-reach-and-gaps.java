class Solution {
    public int minChanges(int[] nums, int k) {
        int n = nums.length;
        int pairs = n / 2;
        // reachCount[r]: pairs whose reach is r, the widest gap one change can make. gapCount[g]: pairs already at gap g.
        int[] reachCount = new int[k + 1];
        int[] gapCount = new int[k + 1];
        for (int i = 0; i < pairs; i++) {
            int low = Math.min(nums[i], nums[n - 1 - i]);
            int high = Math.max(nums[i], nums[n - 1 - i]);
            int gap = high - low;
            // Keep the high value and drop the other to 0, or keep the low value and raise the other to k.
            int reach = Math.max(high, k - low);
            reachCount[reach]++;
            gapCount[gap]++;
        }
        int most = 2 * pairs;  // two changes for every pair
        int best = most;
        int reachable = 0;  // pairs whose reach is x or more, counted down from k
        for (int x = k; x >= 0; x--) {
            reachable += reachCount[x];
            // A pair that can reach x saves one change, and a pair already at x saves one more.
            int cost = most - reachable - gapCount[x];
            best = Math.min(best, cost);
        }
        return best;
    }
}
