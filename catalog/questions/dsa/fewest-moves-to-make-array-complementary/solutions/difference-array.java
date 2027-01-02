class Solution {
    public int minMoves(int[] nums, int limit) {
        int n = nums.length, pairs = n / 2;
        // gain[t]: change in how many pairs can make total t with one move; exact[t]: pairs that make t now.
        int[] gain = new int[2 * limit + 2];
        int[] exact = new int[2 * limit + 2];
        for (int i = 0; i < pairs; i++) {
            int low = Math.min(nums[i], nums[n - 1 - i]), high = Math.max(nums[i], nums[n - 1 - i]);
            int now = low + high;
            int first = low + 1;      // the lowest total one move can make
            int last = high + limit;  // the highest
            gain[first]++;
            gain[last + 1]--;
            exact[now]++;
        }
        int most = 2 * pairs;  // two moves for every pair
        int best = most, reachable = 0;
        for (int total = 2; total <= 2 * limit; total++) {
            reachable += gain[total];
            // A pair that can make the total saves one move, and a pair that makes it now saves one more.
            int cost = most - reachable - exact[total];
            best = Math.min(best, cost);
        }
        return best;
    }
}
