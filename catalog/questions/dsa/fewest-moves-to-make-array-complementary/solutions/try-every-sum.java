class Solution {
    public int minMoves(int[] nums, int limit) {
        int n = nums.length, pairs = n / 2;
        int[] sums = new int[pairs];
        int[] firsts = new int[pairs];
        int[] lasts = new int[pairs];
        for (int i = 0; i < pairs; i++) {
            int low = Math.min(nums[i], nums[n - 1 - i]), high = Math.max(nums[i], nums[n - 1 - i]);
            // One move keeps one value and sets the other to anything from 1 to limit.
            sums[i] = low + high;
            firsts[i] = low + 1;       // keep the low value, set the other to 1
            lasts[i] = high + limit;   // keep the high value, set the other to limit
        }
        int best = 2 * pairs;
        for (int total = 2; total <= 2 * limit; total++) {
            // A pair costs 0 when it makes the total now, 1 when one move can make it, and 2 otherwise.
            int cost = 0;
            for (int i = 0; i < pairs; i++) {
                if (sums[i] == total) continue;
                cost += firsts[i] <= total && total <= lasts[i] ? 1 : 2;
            }
            best = Math.min(best, cost);
        }
        return best;
    }
}
