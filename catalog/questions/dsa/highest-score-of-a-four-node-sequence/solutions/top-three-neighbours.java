class Solution {
    public int maximumScore(int[] scores, int[][] edges) {
        int n = scores.length;
        List<List<Integer>> neighbours = new ArrayList<>();
        for (int i = 0; i < n; i++) neighbours.add(new ArrayList<>());
        for (int[] e : edges) {
            neighbours.get(e[0]).add(e[1]);
            neighbours.get(e[1]).add(e[0]);
        }
        // Keep the three best-scoring neighbours of each node.
        int[][] best = new int[n][];
        for (int v = 0; v < n; v++) {
            List<Integer> ns = new ArrayList<>(neighbours.get(v));
            ns.sort((p, q) -> scores[q] - scores[p]);
            int keep = Math.min(3, ns.size());
            best[v] = new int[keep];
            for (int i = 0; i < keep; i++) best[v][i] = ns.get(i);
        }
        int answer = -1;
        for (int[] e : edges) {
            for (int dir = 0; dir < 2; dir++) {
                int u = dir == 0 ? e[0] : e[1];
                int v = dir == 0 ? e[1] : e[0];
                for (int x : best[u]) {
                    if (x == v) continue;
                    for (int y : best[v]) {
                        if (y == u || y == x) continue;
                        answer = Math.max(answer, scores[x] + scores[u] + scores[v] + scores[y]);
                    }
                }
            }
        }
        return answer;
    }
}
