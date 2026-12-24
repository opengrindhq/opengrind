class Solution {
    public boolean validPath(int n, int[][] edges, int source, int destination) {
        boolean[] reached = new boolean[n];
        reached[source] = true;
        boolean changed = true;
        while (changed) {
            changed = false;
            for (int[] edge : edges) {
                int u = edge[0];
                int v = edge[1];
                if (reached[u] != reached[v]) {
                    reached[u] = true;
                    reached[v] = true;
                    changed = true;
                }
            }
        }
        return reached[destination];
    }
}
