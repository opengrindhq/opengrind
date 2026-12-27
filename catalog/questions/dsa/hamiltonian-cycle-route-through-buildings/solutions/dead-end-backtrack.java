class Solution {
    public List<List<Integer>> hamiltonianRoute(int[] xs, int[] ys, int[][] adjacent) {
        int n = xs.length;
        int full = (1 << n) - 1;
        boolean[][] dead = new boolean[1 << n][n];
        List<Integer> path = new ArrayList<>();
        path.add(0);
        if (!extend(0, 1, full, adjacent, dead, path)) {
            return Arrays.asList(Arrays.asList(-1));
        }
        path.add(0);
        List<List<Integer>> route = new ArrayList<>();
        for (int i : path) {
            route.add(Arrays.asList(xs[i], ys[i]));
        }
        return route;
    }

    private boolean extend(int node, int mask, int full, int[][] adjacent, boolean[][] dead, List<Integer> path) {
        if (mask == full) {
            return adjacent[node][0] == 1;
        }
        boolean known = dead[mask][node];
        // Unused buildings one road away. A state that already failed has none worth trying.
        List<Integer> roads = new ArrayList<>();
        for (int b = 0; b < adjacent.length && !known; b++) {
            if (((mask >> b) & 1) == 0 && adjacent[node][b] == 1) {
                roads.add(b);
            }
        }
        for (int nxt : roads) {
            path.add(nxt);
            if (extend(nxt, mask | (1 << nxt), full, adjacent, dead, path)) {
                return true;
            }
            path.remove(path.size() - 1);
        }
        dead[mask][node] = true;
        return false;
    }
}
