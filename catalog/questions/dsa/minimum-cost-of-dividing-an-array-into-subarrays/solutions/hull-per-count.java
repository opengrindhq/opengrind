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
            // kept from head to size holds the cuts that can still win, earliest first. Seen as a line over the rate, cut a
            // starts at before[a] and climbs by the cost after it, so a later cut climbs more slowly.
            int[] kept = new int[n + 1];
            int head = 0;
            int size = 0;
            for (int b = pieces; b <= n; b++) {
                int a = b - 1;
                if (before[a] < INF) {
                    while (size - head >= 2) {
                        int first = kept[size - 2], middle = kept[size - 1];
                        long extraMiddle = before[middle] - before[first], savedMiddle = total[middle] - total[first];
                        long extraNew = before[a] - before[middle], savedNew = total[a] - total[middle];
                        // Middle beats first from rate extraMiddle / savedMiddle, and a beats middle from
                        // extraNew / savedNew. Multiplied out, so nothing is rounded. Every total stays below
                        // 2 * 10^12 and every saving below 10^6 + 1, so the products fit in 64 bits.
                        if (extraNew * savedMiddle > extraMiddle * savedNew) break;
                        size--;
                    }
                    kept[size] = a;
                    size++;
                }
                // The rate only rises with b, so a cut that falls behind never leads again.
                long rate = prefix[b] + (long) k * pieces;
                while (size - head >= 2) {
                    int first = kept[head], second = kept[head + 1];
                    long firstTotal = before[first] + rate * (total[b] - total[first]);
                    long secondTotal = before[second] + rate * (total[b] - total[second]);
                    if (secondTotal > firstTotal) break;
                    head++;
                }
                int cut = kept[head];
                long covered = total[b] - total[cut];
                long price = before[cut] + rate * covered;
                best[b] = price;
            }
            answer = Math.min(answer, best[n]);
        }
        return answer;
    }
}
