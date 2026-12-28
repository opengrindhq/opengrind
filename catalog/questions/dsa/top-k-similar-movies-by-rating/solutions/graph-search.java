class Solution {
    public int[] topKSimilar(int[] ratings, int[][] edges, int target, int k) {
        int n = ratings.length;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        boolean[] seen = new boolean[n];
        seen[target] = true;
        Deque<Integer> todo = new ArrayDeque<>();
        todo.push(target);
        List<Integer> found = new ArrayList<>();
        while (!todo.isEmpty()) {
            int u = todo.pop();
            for (int v : adj.get(u)) {
                if (!seen[v]) {
                    seen[v] = true;
                    found.add(v);
                    todo.push(v);
                }
            }
        }
        List<Integer> ranked = new ArrayList<>(found);
        ranked.sort((a, b) -> ratings[a] != ratings[b] ? ratings[b] - ratings[a] : a - b);
        int[] best = new int[Math.min(k, ranked.size())];
        for (int i = 0; i < best.length; i++) best[i] = ranked.get(i);
        return best;
    }
}
