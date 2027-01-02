class Solution {
    public int earliestTime(int n, int[][] edges, int k) {
        edges = edges.clone();
        Arrays.sort(edges, (x, y) -> Integer.compare(x[0], y[0]));
        List<int[]> made = new ArrayList<>();
        for (int[] edge : edges) {
            made.add(edge);
            int longest = greatestDistance(n, made, k);
            if (longest <= k) return edge[0];
        }
        return -1;
    }

    // The greatest distance between two users, or n if someone can't be reached.
    // Stops at the first distance over k.
    private int greatestDistance(int n, List<int[]> made, int k) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] edge : made) {
            adj.get(edge[1]).add(edge[2]);
            adj.get(edge[2]).add(edge[1]);
        }
        int longest = 0;
        for (int s = 0; s < n; s++) {
            int[] dist = new int[n];
            Arrays.fill(dist, -1);
            dist[s] = 0;
            List<Integer> ring = List.of(s);
            int far = 0;
            int missing = n - 1;
            while (true) {
                List<Integer> next = new ArrayList<>();
                for (int u : ring) {
                    for (int v : adj.get(u)) {
                        if (dist[v] < 0) {
                            dist[v] = far + 1;
                            next.add(v);
                        }
                    }
                }
                if (next.isEmpty()) break;
                far++;
                missing -= next.size();
                ring = next;
            }
            if (missing > 0) return n;
            if (far > k) return far;
            longest = Math.max(longest, far);
        }
        return longest;
    }
}
