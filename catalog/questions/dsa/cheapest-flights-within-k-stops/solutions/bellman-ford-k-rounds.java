class Solution {
    public int findCheapestPrice(int n, int[][] flights, int src, int dst, int k) {
        final long INF = 1000000000000000000L;
        long[] cost = new long[n];
        Arrays.fill(cost, INF);
        cost[src] = 0;
        // After round j, cost[c] is the cheapest trip to c using at most j flights.
        for (int round = 0; round <= k; round++) {
            long[] before = cost.clone();
            for (int[] f : flights) {
                int a = f[0], b = f[1], price = f[2];
                long total = before[a] + price;
                if (total < cost[b]) {
                    cost[b] = total;
                }
            }
        }
        return cost[dst] >= INF ? -1 : (int) cost[dst];
    }
}
