class Solution {
    public int rootCount(int[][] edges, int[][] guesses, int k) {
        int n = edges.length + 1;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        Set<Long> guessed = new HashSet<>();
        for (int[] g : guesses) guessed.add((long) g[0] * n + g[1]);
        int[] parent = new int[n];
        Arrays.fill(parent, -1);
        boolean[] seen = new boolean[n];
        int[] order = new int[n];
        int head = 0, tail = 0;
        order[tail++] = 0;
        seen[0] = true;
        while (head < tail) {
            int u = order[head++];
            for (int w : adj.get(u)) {
                if (!seen[w]) {
                    seen[w] = true;
                    parent[w] = u;
                    order[tail++] = w;
                }
            }
        }
        int[] correct = new int[n];
        for (int[] g : guesses)
            if (parent[g[1]] == g[0]) correct[0]++;
        for (int i = 1; i < n; i++) {
            int v = order[i], p = parent[v];
            // Moving the root from p to v swaps who is the parent on this one edge, and on no other.
            int lost = guessed.contains((long) p * n + v) ? 1 : 0;
            int gained = guessed.contains((long) v * n + p) ? 1 : 0;
            correct[v] = correct[p] - lost + gained;
        }
        int answer = 0;
        for (int c : correct)
            if (c >= k) answer++;
        return answer;
    }
}
