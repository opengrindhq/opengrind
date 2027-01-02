class Solution {
    public int[] sizeGapAfterEdges(int n, int[][] edges) {
        int[] parent = new int[n];
        int[] size = new int[n];
        for (int i = 0; i < n; i++) {
            parent[i] = i;
            size[i] = 1;
        }
        int even = 0, odd = 0, gap = 0;
        int[] result = new int[edges.length];
        for (int i = 0; i < edges.length; i++) {
            int a = rootOf(parent, edges[i][0]);
            int b = rootOf(parent, edges[i][1]);
            if (a != b) {
                int[] roots = {a, b};
                for (int r : roots) {
                    if (size[r] >= 2) {
                        if (size[r] % 2 == 0) even--; else odd--;
                    }
                }
                if (size[a] < size[b]) { int t = a; a = b; b = t; }
                int kept = size[a], moved = size[b];
                int merged = kept + moved;
                parent[b] = a;
                size[a] = merged;
                if (merged % 2 == 0) even++; else odd++;
            }
            gap = Math.abs(even - odd);
            result[i] = gap;
        }
        return result;
    }

    private int rootOf(int[] parent, int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }
}
