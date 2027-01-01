class Solution {
    public int[] countAtDistance(int n, int[][] edges, int[][] queries) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i <= n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        int[] answers = new int[queries.length];
        for (int k = 0; k < queries.length; k++) {
            int s = queries[k][0], t = queries[k][1];
            int[] dist = new int[n + 1];
            Arrays.fill(dist, -1);
            dist[s] = 0;
            Deque<Integer> queue = new ArrayDeque<>();
            queue.add(s);
            while (!queue.isEmpty()) {
                int u = queue.poll();
                int far = dist[u] + 1;
                for (int w : adj.get(u)) {
                    if (dist[w] < 0) {
                        dist[w] = far;
                        queue.add(w);
                    }
                }
            }
            int count = 0;
            for (int i = 1; i <= n; i++) {
                if (dist[i] == t) count++;
            }
            answers[k] = count;
        }
        return answers;
    }
}
