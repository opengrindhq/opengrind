class Solution {
    public boolean hasCycle(int[][] adj) {
        int n = adj.length;
        // Each edge once: adj lists it from both of its ends.
        List<int[]> edges = new ArrayList<>();
        for (int u = 0; u < n; u++) {
            for (int v : adj[u]) {
                if (u < v) edges.add(new int[] {u, v});
            }
        }
        for (int[] edge : edges) {
            int a = edge[0];
            int b = edge[1];
            // Search from a without using the edge a-b.
            boolean[] seen = new boolean[n];
            seen[a] = true;
            List<Integer> found = new ArrayList<>();
            found.add(a);
            int head = 0;
            while (head < found.size()) {
                int u = found.get(head);
                head++;
                for (int v : adj[u]) {
                    // Skip the edge taken out. From b it only leads back to a, which is seen already.
                    if (u == a && v == b) continue;
                    if (!seen[v]) {
                        seen[v] = true;
                        found.add(v);
                    }
                }
            }
            boolean joined = seen[b];
            if (joined) return true;
        }
        return false;
    }
}
