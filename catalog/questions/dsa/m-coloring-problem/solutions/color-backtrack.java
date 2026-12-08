class Solution {
    private boolean paint(int v, int used, int n, int m, List<List<Integer>> neighbors, int[] color) {
        if (v == n) return true;
        for (int c = 0; c < Math.min(m, used + 1); c++) {
            boolean clash = false;
            for (int u : neighbors.get(v)) {
                if (color[u] == c) {
                    clash = true;
                    break;
                }
            }
            if (clash) continue;
            color[v] = c;
            if (paint(v + 1, Math.max(used, c + 1), n, m, neighbors, color)) return true;
            color[v] = -1;
        }
        return false;
    }

    public boolean canColor(int n, int[][] edges, int m) {
        List<List<Integer>> neighbors = new ArrayList<>();
        for (int i = 0; i < n; i++) neighbors.add(new ArrayList<>());
        for (int[] e : edges) {
            neighbors.get(e[0]).add(e[1]);
            neighbors.get(e[1]).add(e[0]);
        }
        int[] color = new int[n];
        Arrays.fill(color, -1);
        return paint(0, 0, n, m, neighbors, color);
    }
}
