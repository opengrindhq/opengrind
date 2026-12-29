class Solution {
    public int[] minCosts(int[] cost, int[] features) {
        int n = cost.length;
        final int INF = 1000000000;
        // best[k] is the cheapest total of k models that have both features between them.
        int[] best = new int[n + 1];
        Arrays.fill(best, INF);
        // Each number pick is one group: its bit i says whether model i is in it.
        for (long pick = 1; pick < (1L << n); pick++) {
            List<Integer> group = new ArrayList<>();
            for (int i = 0; i < n; i++) {
                if ((pick >> i & 1) == 1) {
                    group.add(i);
                }
            }
            int count = group.size();
            int total = 0;
            int covers = 0;
            for (int i : group) {
                total += cost[i];
                covers |= features[i];
            }
            if (covers == 3 && total < best[count]) {
                best[count] = total;
            }
        }
        int[] result = new int[n];
        for (int k = 1; k <= n; k++) {
            result[k - 1] = best[k] < INF ? best[k] : -1;
        }
        return result;
    }
}
