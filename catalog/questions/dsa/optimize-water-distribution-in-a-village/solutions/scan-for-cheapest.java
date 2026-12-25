class Solution {
    public int minCostToSupplyWater(int[] wells, int[][] pipes) {
        int n = wells.length;
        // Node 0 is an imaginary source. A well at a house is a line from the source to it.
        List<int[]> options = new ArrayList<>();
        for (int house = 1; house <= n; house++) options.add(new int[]{0, house, wells[house - 1]});
        for (int[] pipe : pipes) options.add(pipe);
        int[] group = new int[n + 1];
        for (int node = 0; node <= n; node++) group[node] = node;
        int total = 0;
        for (int round = 0; round < n; round++) {
            int[] best = null;
            for (int[] option : options) {
                int a = option[0], b = option[1], cost = option[2];
                if (group[a] != group[b] && (best == null || cost < best[2])) {
                    best = option;
                }
            }
            int a = best[0], b = best[1], cost = best[2];
            int oldLabel = group[b], newLabel = group[a];
            for (int node = 0; node <= n; node++) {
                if (group[node] == oldLabel) group[node] = newLabel;
            }
            total += cost;
        }
        return total;
    }
}
