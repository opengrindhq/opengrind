class Solution {
    public double frogPosition(int n, int[][] edges, int t, int target) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i <= n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        int[] cameFrom = new int[n + 1];
        // chance[v]: how likely the frog is to be on v now.
        double[] chance = new double[n + 1];
        chance[1] = 1.0;
        for (int second = 1; second <= t; second++) {
            double[] later = new double[n + 1];
            for (int v = 1; v <= n; v++) {
                if (chance[v] == 0) continue;
                int ways = adj.get(v).size() - (v == 1 ? 0 : 1);
                if (ways == 0) {
                    // A dead end: the frog stays, and so does its chance.
                    later[v] = chance[v];
                    continue;
                }
                for (int w : adj.get(v)) {
                    if (w != cameFrom[v]) {
                        cameFrom[w] = v;
                        later[w] = chance[v] / ways;
                    }
                }
            }
            chance = later;
        }
        return chance[target];
    }
}
