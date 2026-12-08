class Solution {
    public int minCostToForm(String[] parts, int[] costs, String target) {
        int n = target.length();
        int INF = 1000000000;
        int[] best = new int[n + 1];
        Arrays.fill(best, INF);
        best[0] = 0;
        for (int end = 1; end <= n; end++) {
            for (int k = 0; k < parts.length; k++) {
                int start = end - parts[k].length();
                if (start < 0 || !target.startsWith(parts[k], start)) continue;
                int cheapest = INF;
                for (int q = start; q < end; q++) cheapest = Math.min(cheapest, best[q]);
                if (cheapest < INF && cheapest + costs[k] < best[end]) best[end] = cheapest + costs[k];
            }
        }
        return best[n] == INF ? -1 : best[n];
    }
}
