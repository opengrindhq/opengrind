class Solution {
    private int find(int[] parent, int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }

    private boolean join(int[] parent, int a, int b) {
        int ra = find(parent, a), rb = find(parent, b);
        if (ra == rb) return false;
        parent[ra] = rb;
        return true;
    }

    public int maxNumEdgesToRemove(int n, int[][] edges) {
        int[] alice = new int[n + 1], bob = new int[n + 1];
        for (int i = 0; i <= n; i++) {
            alice[i] = i;
            bob[i] = i;
        }
        int aliceGroups = n, bobGroups = n, kept = 0;
        // A shared edge that is kept serves both travellers, so shared edges go first.
        for (int[] e : edges) {
            int kind = e[0], u = e[1], v = e[2];
            if (kind == 3) {
                boolean joinsAlice = join(alice, u, v);
                boolean joinsBob = join(bob, u, v);
                if (joinsAlice) aliceGroups--;
                if (joinsBob) bobGroups--;
                if (joinsAlice || joinsBob) kept++;
            }
        }
        for (int[] e : edges) {
            int kind = e[0], u = e[1], v = e[2];
            if (kind == 1) {
                boolean joinsAlice = join(alice, u, v);
                if (joinsAlice) {
                    aliceGroups--;
                    kept++;
                }
            } else if (kind == 2) {
                boolean joinsBob = join(bob, u, v);
                if (joinsBob) {
                    bobGroups--;
                    kept++;
                }
            }
        }
        if (aliceGroups != 1 || bobGroups != 1) return -1;
        return edges.length - kept;
    }
}
