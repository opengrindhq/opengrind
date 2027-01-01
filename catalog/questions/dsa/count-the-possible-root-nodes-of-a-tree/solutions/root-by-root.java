class Solution {
    public int rootCount(int[][] edges, int[][] guesses, int k) {
        int n = edges.length + 1;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        int answer = 0;
        for (int root = 0; root < n; root++) {
            // Walk outward from this root: whoever finds a node is its parent.
            int[] parent = new int[n];
            Arrays.fill(parent, -1);
            boolean[] seen = new boolean[n];
            seen[root] = true;
            Deque<Integer> queue = new ArrayDeque<>();
            queue.add(root);
            while (!queue.isEmpty()) {
                int u = queue.poll();
                for (int w : adj.get(u)) {
                    if (!seen[w]) {
                        seen[w] = true;
                        parent[w] = u;
                        queue.add(w);
                    }
                }
            }
            int correct = 0;
            for (int[] g : guesses)
                if (parent[g[1]] == g[0]) correct++;
            if (correct >= k) answer++;
        }
        return answer;
    }
}
