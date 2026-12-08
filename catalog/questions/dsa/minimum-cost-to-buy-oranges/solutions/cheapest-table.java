class Solution {
    public int minOrangeCost(int[] cost, int w) {
        long INF = 1000000000000000000L;
        long[] best = new long[w + 1];
        Arrays.fill(best, INF);
        best[0] = 0;
        for (int x = 1; x <= w; x++) {
            for (int i = 0; i < cost.length; i++) {
                int size = i + 1;
                if (cost[i] == -1 || size > x) continue;
                best[x] = Math.min(best[x], best[x - size] + cost[i]);
            }
        }
        return best[w] >= INF ? -1 : (int) best[w];
    }
}
