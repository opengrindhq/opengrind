class Solution {
    public int earliestAcquaintance(int n, int[][] logs) {
        int[][] ordered = logs.clone();
        Arrays.sort(ordered, (x, y) -> Integer.compare(x[0], y[0]));
        for (int end = 0; end < ordered.length; end++) {
            int[] parent = new int[n];
            for (int i = 0; i < n; i++) parent[i] = i;
            int groups = n;
            for (int k = 0; k <= end; k++) {
                int rootA = root(parent, ordered[k][1]), rootB = root(parent, ordered[k][2]);
                if (rootA != rootB) {
                    parent[rootA] = rootB;
                    groups--;
                }
            }
            if (groups == 1) return ordered[end][0];
        }
        return -1;
    }

    private int root(int[] parent, int x) {
        while (parent[x] != x) x = parent[x];
        return x;
    }
}
