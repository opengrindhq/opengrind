class Solution {
    private int[][] adjacent;
    private int n;
    private int[] cycle;
    private boolean[] used;

    public List<List<Integer>> hamiltonianRoute(int[] xs, int[] ys, int[][] adjacent) {
        this.adjacent = adjacent;
        n = xs.length;
        // The head sits at both ends. Only the buildings between them change order.
        cycle = new int[n + 1];
        used = new boolean[n];
        if (!place(1)) {
            return Arrays.asList(Arrays.asList(-1));
        }
        List<List<Integer>> route = new ArrayList<>();
        for (int i : cycle) {
            route.add(Arrays.asList(xs[i], ys[i]));
        }
        return route;
    }

    // Fill the order from `spot` on, lowest building first. Check the roads once the order is full.
    private boolean place(int spot) {
        if (spot == n) {
            int driven = 0;
            while (driven < n && adjacent[cycle[driven]][cycle[driven + 1]] == 1) {
                driven++;
            }
            return driven == n;
        }
        for (int building = 1; building < n; building++) {
            if (used[building]) continue;
            used[building] = true;
            cycle[spot] = building;
            if (place(spot + 1)) return true;
            used[building] = false;
        }
        return false;
    }
}
