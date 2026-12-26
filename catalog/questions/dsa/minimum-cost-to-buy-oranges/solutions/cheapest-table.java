class Solution {
    public int minOrangeCost(int[] cost, int w) {
        long INF = 1000000000000000000L;  // no way to buy this weight found
        long[] best = new long[w + 1];
        Arrays.fill(best, INF);
        best[0] = 0;  // best[x] is the lowest price for exactly x kg
        for (int x = 1; x <= w; x++) {
            for (int i = 0; i < cost.length; i++) {
                int size = i + 1;
                int price = cost[i];
                if (price == -1 || size > x) continue;
                int rest = x - size;  // smaller than x, so best[rest] is final
                long total = best[rest] + price;
                best[x] = Math.min(best[x], total);
            }
        }
        return best[w] >= INF ? -1 : (int) best[w];
    }
}
