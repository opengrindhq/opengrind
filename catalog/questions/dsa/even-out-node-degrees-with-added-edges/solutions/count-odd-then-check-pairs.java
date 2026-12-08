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
            // Both new edges must meet at a third node that is not joined to either one yet.
            Set<Integer> taken = new HashSet<>(adj.get(u));
            taken.addAll(adj.get(v));
            taken.add(u);
            taken.add(v);
            return taken.size() < n;
        }
        if (odd.size() == 4) {
            int a = odd.get(0), b = odd.get(1), c = odd.get(2), d = odd.get(3);
            return (!adj.get(a).contains(b) && !adj.get(c).contains(d))
                || (!adj.get(a).contains(c) && !adj.get(b).contains(d))
                || (!adj.get(a).contains(d) && !adj.get(b).contains(c));
        }
        return false;
    }
}
