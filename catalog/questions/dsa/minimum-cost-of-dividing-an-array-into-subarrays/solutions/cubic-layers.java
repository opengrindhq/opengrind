class Solution {
    public long minimumCost(int[] nums, int[] cost, int k) {
        final long INF = Long.MAX_VALUE;
        int n = nums.length;
        // prefix[b]: the sum of the first b numbers. total[b]: the sum of the first b costs.
        long[] prefix = new long[n + 1];
        long[] total = new long[n + 1];
        for (int j = 0; j < n; j++) {
            prefix[j + 1] = prefix[j] + nums[j];
            total[j + 1] = total[j] + cost[j];
        }
        // best[b]: the cheapest way to cut the first b numbers into exactly `pieces` pieces, INF when there is none.
        long[] best = new long[n + 1];
        Arrays.fill(best, INF);
        best[0] = 0;
        long answer = INF;
        for (int pieces = 1; pieces <= n; pieces++) {
            long[] before = best;
            best = new long[n + 1];
            Arrays.fill(best, INF);
            for (int b = pieces; b <= n; b++) {
                // The last piece runs from cut a (after the first a numbers) to b, and all its costs share one rate.
                long rate = prefix[b] + (long) k * pieces;
                long price = INF;
                for (int a = 0; a < b; a++) {
                    if (before[a] == INF) continue;
                    long covered = total[b] - total[a];
                    price = Math.min(price, before[a] + rate * covered);
                }
                best[b] = price;
            }
            answer = Math.min(answer, best[n]);
        }
        return answer;
    }
}
