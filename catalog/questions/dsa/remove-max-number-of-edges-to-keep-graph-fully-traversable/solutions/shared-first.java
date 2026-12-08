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
        for (int[] e : edges) {
            if (e[0] == 3) {
                boolean a = join(alice, e[1], e[2]);
                boolean b = join(bob, e[1], e[2]);
                if (a) aliceGroups--;
                if (b) bobGroups--;
                if (a || b) kept++;
            }
        }
        for (int[] e : edges) {
            if (e[0] == 1 && join(alice, e[1], e[2])) {
                aliceGroups--;
                kept++;
            } else if (e[0] == 2 && join(bob, e[1], e[2])) {
                bobGroups--;
                kept++;
            }
        }
        if (aliceGroups != 1 || bobGroups != 1) return -1;
        return edges.length - kept;
    }
}
