class Solution {
    public long minMoves(int[] nums, int x, int k) {
        int n = nums.length;
        // cost[start]: the fewest moves that make the block starting there equal.
        long[] cost = new long[n - x + 1];
        for (int start = 0; start + x <= n; start++) {
            int[] block = Arrays.copyOfRange(nums, start, start + x);
            Arrays.sort(block);
            int median = block[(x - 1) / 2];
            long moves = 0;
            for (int v : block) moves += Math.abs(v - median);
            cost[start] = moves;
        }

        // best[end]: the fewest moves for the blocks chosen so far, all inside the first `end` numbers.
        final long INF = 1L << 62;
        long[] best = new long[n + 1];
        for (int used = 1; used <= k; used++) {
            long[] cur = new long[n + 1];
            Arrays.fill(cur, INF);
            for (int end = x; end <= n; end++) {
                int first = end - x;           // the newest block covers first..end - 1
                long before = best[first];     // the other blocks fit in front of it
                long take = before + cost[first];
                long skip = cur[end - 1];      // number end - 1 is in no block
                cur[end] = Math.min(take, skip);
            }
            best = cur;
        }
        return best[n];
    }
}
