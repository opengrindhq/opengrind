import java.util.Arrays;

class Solution {
    public long minMoves(int[] nums, int k, int maxChanges) {
        int n = nums.length;
        int created = Math.min(k, maxChanges);
        int ones = 0;
        for (int x : nums) if (x == 1) ones++;
        long best = Long.MAX_VALUE;
        for (int a = 0; a < n; a++) {
            // A one already in the row costs its distance to a. A created one costs 2: create it beside a, slide it in.
            int[] distances = new int[n];
            for (int i = 0; i < n; i++) distances[i] = Math.abs(i - a);
            int[] prices = new int[ones + created];
            int p = 0;
            for (int i = 0; i < n; i++) if (nums[i] == 1) prices[p++] = distances[i];
            while (p < prices.length) prices[p++] = 2;
            Arrays.sort(prices);
            long total = 0;
            for (int i = 0; i < k; i++) total += prices[i];
            best = Math.min(best, total);
        }
        return best;
    }
}
