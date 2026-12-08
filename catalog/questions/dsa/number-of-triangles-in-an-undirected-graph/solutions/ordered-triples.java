class Solution {
    public int countTriangles(int[][] adj) {
        int n = adj.length;
        int count = 0;
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                if (adj[i][j] == 0) continue;
                for (int k = j + 1; k < n; k++) {
                    if (adj[j][k] == 1 && adj[i][k] == 1) count++;
                }
            }
        }
        return count;
    }
}
