class Solution {
    public int findRoot(int n, int[][] edges) {
        int[] degree = new int[n];
        for (int[] e : edges) {
            int a = e[0], b = e[1];
            degree[a]++;
            degree[b]++;
        }
        for (int node = 0; node < n; node++) {
            if (degree[node] <= 2) return node;
        }
        return -1;
    }
}
