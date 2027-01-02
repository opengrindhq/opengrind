class Solution {
    public int earliestArrival(int n, int[][] channels, int source, int dest) {
        int inf = Integer.MAX_VALUE;
        int[] arrive = new int[n];
        Arrays.fill(arrive, inf);
        arrive[source] = 0;
        boolean changed = true;
        while (changed) {
            changed = false;
            for (int[] c : channels) {
                int a = c[0], b = c[1], t = c[2];
                for (int side = 0; side < 2; side++) {
                    int u = side == 0 ? a : b;
                    int v = side == 0 ? b : a;
                    if (arrive[u] == inf) continue;
                    int when = Math.max(arrive[u], t);
                    if (when < arrive[v]) {
                        arrive[v] = when;
                        changed = true;
                    }
                }
            }
        }
        return arrive[dest] < inf ? arrive[dest] : -1;
    }
}
