class Solution {
    public long minimumCost(int[] nums, int k, int dist) {
        int n = nums.length;
        int need = k - 1;
        long best = Long.MAX_VALUE;
        for (int left = 1; left < n - dist; left++) {
            int right = left + dist;
            // Any `need` positions from left to right are allowed starts, so take the cheapest.
            int[] window = Arrays.copyOfRange(nums, left, right + 1);
            Arrays.sort(window);
            long cost = 0;
            for (int r = 0; r < need; r++) cost += window[r];
            best = Math.min(best, cost);
        }
        long total = nums[0] + best;
        return total;
    }
}
