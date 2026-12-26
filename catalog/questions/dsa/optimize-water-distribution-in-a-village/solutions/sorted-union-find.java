class Solution {
    public int minCostToSupplyWater(int[] wells, int[][] pipes) {
        int n = wells.length;
        // Node 0 is an imaginary source. A well at a house is a line from the source to it.
        List<int[]> options = new ArrayList<>();
        for (int house = 1; house <= n; house++) options.add(new int[]{0, house, wells[house - 1]});
        for (int[] pipe : pipes) options.add(pipe);
        options.sort((x, y) -> Integer.compare(x[2], y[2]));
        int[] parent = new int[n + 1];
        for (int node = 0; node <= n; node++) parent[node] = node;
        int total = 0;
        for (int[] option : options) {
            int a = option[0], b = option[1], cost = option[2];
            int rootA = find(parent, a), rootB = find(parent, b);
            if (rootA != rootB) {
                parent[rootA] = rootB;
                total += cost;
            }
        }
        return total;
    }

    private int find(int[] parent, int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }
}
