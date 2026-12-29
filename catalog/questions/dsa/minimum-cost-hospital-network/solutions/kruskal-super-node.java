class Solution {
    public int minHospitalCost(int cities, int[][] roads, int hospitalCost) {
        int hub = cities;
        int[] parent = new int[cities + 1];
        for (int i = 0; i <= cities; i++) {
            parent[i] = i;
        }
        List<int[]> edges = new ArrayList<>();
        for (int[] r : roads) {
            edges.add(new int[]{r[2], r[0], r[1]});
        }
        for (int c = 0; c < cities; c++) {
            edges.add(new int[]{hospitalCost, c, hub});
        }
        edges.sort((x, y) -> Integer.compare(x[0], y[0]));
        int total = 0;
        for (int[] e : edges) {
            int rootA = find(parent, e[1]);
            int rootB = find(parent, e[2]);
            if (rootA != rootB) {
                parent[rootA] = rootB;
                total += e[0];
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
