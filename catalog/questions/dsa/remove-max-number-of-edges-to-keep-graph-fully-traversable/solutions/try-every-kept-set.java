import java.util.ArrayList;
import java.util.List;

class Solution {
    private int find(int[] parent, int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }

    private boolean reachesAll(int n, List<int[]> chosen, int own) {
        int[] parent = new int[n + 1];
        for (int i = 0; i <= n; i++) parent[i] = i;
        int groups = n;
        for (int[] e : chosen) {
            if (e[0] == own || e[0] == 3) {
                int ru = find(parent, e[1]), rv = find(parent, e[2]);
                if (ru != rv) {
                    parent[ru] = rv;
                    groups--;
                }
            }
        }
        return groups == 1;
    }

    public int maxNumEdgesToRemove(int n, int[][] edges) {
        int m = edges.length;
        int fewest = -1;  // -1: no set has worked yet
        for (long mask = 0; mask < (1L << m); mask++) {
            List<int[]> chosen = new ArrayList<>();
            for (int i = 0; i < m; i++) {
                if (((mask >> i) & 1) == 1) chosen.add(edges[i]);
            }
            int size = chosen.size();
            if (fewest != -1 && size >= fewest) continue;
            boolean aliceOk = reachesAll(n, chosen, 1);
            boolean bobOk = reachesAll(n, chosen, 2);
            if (aliceOk && bobOk) fewest = size;
        }
        if (fewest == -1) return -1;
        return m - fewest;
    }
}
