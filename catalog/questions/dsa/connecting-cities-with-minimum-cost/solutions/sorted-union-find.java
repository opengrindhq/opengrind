class Solution {
    public int minimumCost(int n, int[][] edges) {
        int[][] roads = edges.clone();
        Arrays.sort(roads, (a, b) -> Integer.compare(a[2], b[2]));
        int[] parent = new int[n + 1];
        for (int i = 0; i <= n; i++) parent[i] = i;
        int total = 0, joined = 0;
        for (int[] road : roads) {
            int u = road[0], v = road[1], cost = road[2];
            int rootU = find(parent, u), rootV = find(parent, v);
            if (rootU != rootV) {
                parent[rootU] = rootV;
                total += cost;
                joined++;
                if (joined == n - 1) break;
            }
        }
        return joined == n - 1 ? total : -1;
    }

    private int find(int[] parent, int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }
}
