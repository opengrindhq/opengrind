class Solution {
    public int findRoot(int n, int[][] edges) {
        int[] degree = new int[n];
        for (int[] e : edges) {
            degree[e[0]]++;
            degree[e[1]]++;
        }
        for (int node = 0; node < n; node++) {
            if (degree[node] <= 2) return node;
        }
        return -1;
    }
}
