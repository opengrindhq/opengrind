class Solution {
    public boolean isPossible(int n, int[][] edges) {
        List<Set<Integer>> adj = new ArrayList<>();
        for (int v = 0; v <= n; v++) {
            adj.add(new HashSet<>());
        }
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        List<Integer> odd = new ArrayList<>();
        for (int v = 1; v <= n; v++) {
            if (adj.get(v).size() % 2 == 1) {
                odd.add(v);
            }
        }
        if (odd.isEmpty()) {
            return true;
        }
        if (odd.size() == 2) {
            int u = odd.get(0), v = odd.get(1);
            if (!adj.get(u).contains(v)) {
                return true;
            }
            // Both new edges must meet at a third node joined to neither. u and v rule themselves out: they are joined.
            for (int w = 1; w <= n; w++) {
                boolean free = !adj.get(u).contains(w) && !adj.get(v).contains(w);
                if (free) {
                    return true;
                }
            }
            return false;
        }
        if (odd.size() == 4) {
            int a = odd.get(0), b = odd.get(1), c = odd.get(2), d = odd.get(3);
            int[][] pairings = {{a, b, c, d}, {a, c, b, d}, {a, d, b, c}};
            for (int[] way : pairings) {
                int p = way[0], q = way[1], r = way[2], s = way[3];
                boolean free = !adj.get(p).contains(q) && !adj.get(r).contains(s);
                if (free) {
                    return true;
                }
            }
        }
        return false;
    }
}
