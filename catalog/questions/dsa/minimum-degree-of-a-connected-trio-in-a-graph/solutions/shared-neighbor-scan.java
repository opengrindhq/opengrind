class Solution {
    public int minTrioDegree(int n, int[][] edges) {
        List<List<Integer>> byDegree = new ArrayList<>();
        for (int i = 0; i <= n; i++) byDegree.add(new ArrayList<>());
        boolean[][] linked = new boolean[n + 1][n + 1];
        for (int[] e : edges) {
            byDegree.get(e[0]).add(e[1]);
            byDegree.get(e[1]).add(e[0]);
            linked[e[0]][e[1]] = true;
            linked[e[1]][e[0]] = true;
        }
        int[] deg = new int[n + 1];
        for (int i = 0; i <= n; i++) deg[i] = byDegree.get(i).size();
        // Neighbors sorted by degree: the first one that also touches the other end is the cheapest third node.
        for (List<Integer> list : byDegree) list.sort((a, b) -> deg[a] - deg[b]);
        int best = -1;
        for (int[] e : edges) {
            int u = e[0], v = e[1];
            int third = 0; // nodes start at 1, so 0 means no third node yet
            for (int w : byDegree.get(u)) {
                if (linked[v][w]) {
                    third = w;
                    break;
                }
            }
            if (third != 0) {
                int total = deg[u] + deg[v] + deg[third];
                // The three edges inside the trio are each in the total twice.
                int d = total - 6;
                if (best == -1 || d < best) best = d;
            }
        }
        return best;
    }
}
