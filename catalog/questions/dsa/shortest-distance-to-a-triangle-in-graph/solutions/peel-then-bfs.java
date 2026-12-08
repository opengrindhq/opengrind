class Solution {
    public int[] triangleDistances(int n, int[][] edges) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        int[] deg = new int[n];
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
            deg[e[0]]++;
            deg[e[1]]++;
        }
        boolean[] removed = new boolean[n];
        Deque<Integer> leaves = new ArrayDeque<>();
        for (int i = 0; i < n; i++)
            if (deg[i] == 1) leaves.push(i);
        while (!leaves.isEmpty()) {
            int u = leaves.pop();
            removed[u] = true;
            for (int w : adj.get(u)) {
                if (!removed[w]) {
                    deg[w]--;
                    if (deg[w] == 1) leaves.push(w);
                }
            }
        }
        int[] dist = new int[n];
        Arrays.fill(dist, -1);
        Deque<Integer> q = new ArrayDeque<>();
        for (int i = 0; i < n; i++) {
            if (!removed[i] && deg[i] >= 2) {
                dist[i] = 0;
                q.add(i);
            }
        }
        while (!q.isEmpty()) {
            int u = q.poll();
            for (int w : adj.get(u)) {
                if (dist[w] == -1) {
                    dist[w] = dist[u] + 1;
                    q.add(w);
                }
            }
        }
        return dist;
    }
}
