class Solution {
    public int minCostToSupplyWater(int[] wells, int[][] pipes) {
        int n = wells.length;
        // House 0 is the imaginary source: an option from it to a house is that house's well.
        List<int[]> options = new ArrayList<>();
        for (int i = 0; i < n; i++) options.add(new int[]{wells[i], 0, i + 1});
        for (int[] p : pipes) options.add(new int[]{p[2], p[0], p[1]});
        options.sort((a, b) -> Integer.compare(a[0], b[0]));
        int[] parent = new int[n + 1];
        for (int i = 0; i <= n; i++) parent[i] = i;
        int total = 0;
        for (int[] option : options) {
            int a = find(parent, option[1]), b = find(parent, option[2]);
            if (a != b) {
                parent[a] = b;
                total += option[0];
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
