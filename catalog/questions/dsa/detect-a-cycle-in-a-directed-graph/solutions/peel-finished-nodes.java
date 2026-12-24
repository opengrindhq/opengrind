class Solution {
    public boolean hasCycle(int[][] adj) {
        int n = adj.length;
        int[] inCount = new int[n];
        for (int[] targets : adj)
            for (int v : targets) inCount[v]++;
        int[] queue = new int[n];
        int size = 0;
        for (int u = 0; u < n; u++)
            if (inCount[u] == 0) queue[size++] = u;
        for (int head = 0; head < size; head++) {
            int u = queue[head];
            for (int v : adj[u])
                if (--inCount[v] == 0) queue[size++] = v;
        }
        return size < n;
    }
}
