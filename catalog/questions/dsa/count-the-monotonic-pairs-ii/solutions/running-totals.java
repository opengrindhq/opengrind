class Solution {
    public int countOfPairs(int[] nums) {
        final long MOD = 1000000007L;
        // ways[v] counts the arrays so far whose first array is v at the current position.
        long[] ways = new long[nums[0] + 1];
        Arrays.fill(ways, 1);
        for (int i = 1; i < nums.length; i++) {
            // The second array can only fall, so the first array rises by at least the rise in nums.
            int step = Math.max(0, nums[i] - nums[i - 1]);
            long[] totals = new long[ways.length];
            long running = 0;
            for (int v = 0; v < ways.length; v++) {
                running = (running + ways[v]) % MOD;
                totals[v] = running;
            }
            long[] next = new long[nums[i] + 1];
            for (int w = 0; w <= nums[i]; w++) {
                int top = Math.min(ways.length - 1, w - step);
                if (top >= 0) next[w] = totals[top];
            }
            ways = next;
        }
        long answer = 0;
        for (long count : ways) {
            answer = (answer + count) % MOD;
        }
        return (int) answer;
    }
}
