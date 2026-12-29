class Solution {
    public int minCostToForm(String[] parts, int[] costs, String target) {
        int n = target.length();
        int INF = 1000000000;  // far above any real total, and safe to add a cost to
        int[] best = new int[n + 1];  // best[i]: the least cost to cover the first i letters
        Arrays.fill(best, INF);
        best[0] = 0;
        for (int end = 1; end <= n; end++) {
            for (int k = 0; k < parts.length; k++) {
                int start = end - parts[k].length();
                if (start < 0 || !target.startsWith(parts[k], start)) continue;
                // The cover before this part may stop anywhere from start to end - 1. Take the cheapest.
                int reach = start;
                for (int q = start + 1; q < end; q++) {
                    if (best[q] < best[reach]) reach = q;
                }
                int cheapest = best[reach];
                int total = cheapest + costs[k];
                best[end] = Math.min(best[end], total);
            }
        }
        return best[n] == INF ? -1 : best[n];
    }
}
