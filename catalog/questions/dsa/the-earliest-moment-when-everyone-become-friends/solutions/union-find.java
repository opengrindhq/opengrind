class Solution {
    public int earliestAcquaintance(int n, int[][] logs) {
        int[][] ordered = logs.clone();
        Arrays.sort(ordered, (x, y) -> Integer.compare(x[0], y[0]));
        int[] parent = new int[n];
        for (int i = 0; i < n; i++) parent[i] = i;
        int groups = n;
        for (int[] entry : ordered) {
            int rootA = root(parent, entry[1]), rootB = root(parent, entry[2]);
            if (rootA != rootB) {
                parent[rootA] = rootB;
                groups--;
                if (groups == 1) return entry[0];
            }
        }
        return -1;
    }

    private int root(int[] parent, int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }
}
