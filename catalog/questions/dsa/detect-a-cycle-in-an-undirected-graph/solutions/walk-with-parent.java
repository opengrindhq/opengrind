class Solution {
    public boolean hasCycle(int[][] adj) {
        int n = adj.length;
        boolean[] seen = new boolean[n];
        int[] parent = new int[n];
        Arrays.fill(parent, -1);
        int[] stack = new int[n];
        for (int start = 0; start < n; start++) {
            if (seen[start]) continue;
            seen[start] = true;
            int top = 0;
            stack[top++] = start;
            while (top > 0) {
                int u = stack[--top];
                for (int v : adj[u]) {
                    if (!seen[v]) {
                        seen[v] = true;
                        parent[v] = u;
                        stack[top++] = v;
                    } else if (v != parent[u]) {
                        return true;
                    }
                }
            }
        }
        return false;
    }
}
