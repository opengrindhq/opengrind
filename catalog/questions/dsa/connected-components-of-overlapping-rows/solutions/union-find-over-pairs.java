class Solution {
    public int numberOfComponents(int[][] properties, int k) {
        int n = properties.length;
        boolean[][] distinct = new boolean[n][101];  // a repeated value is marked once
        for (int i = 0; i < n; i++) {
            for (int value : properties[i]) distinct[i][value] = true;
        }

        int[] parent = new int[n];
        for (int i = 0; i < n; i++) parent[i] = i;

        int groups = n;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int overlap = 0;
                for (int value = 1; value <= 100; value++) {
                    if (distinct[i][value] && distinct[j][value]) overlap++;
                }
                if (overlap >= k) {
                    int rootI = find(parent, i), rootJ = find(parent, j);
                    if (rootI != rootJ) {
                        parent[rootI] = rootJ;
                        groups--;
                    }
                }
            }
        }
        return groups;
    }

    private int find(int[] parent, int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];  // shorten the path as we go
            x = parent[x];
        }
        return x;
    }
}
