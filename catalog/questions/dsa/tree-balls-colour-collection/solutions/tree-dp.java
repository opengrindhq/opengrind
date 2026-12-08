class Solution {
    public int collectBalls(String colours, int[][] edges, int start, int finish) {
        int n = colours.length();
        int[] own = new int[n];
        for (int i = 0; i < n; i++) {
            char c = colours.charAt(i);
            own[i] = c == 'R' ? 1 : (c == 'G' ? 2 : 4);
        }
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        int[] parent = new int[n];
        Arrays.fill(parent, -1);
        boolean[] seen = new boolean[n];
        int[] order = new int[n];
        int head = 0, tail = 0;
        order[tail++] = finish;
        seen[finish] = true;
        while (head < tail) {
            int v = order[head++];
            for (int w : adj.get(v)) {
                if (!seen[w]) {
                    seen[w] = true;
                    parent[w] = v;
                    order[tail++] = w;
                }
            }
        }
        boolean[] onRoute = new boolean[n];
        for (int v = start; ; v = parent[v]) {
            onRoute[v] = true;
            if (v == finish) break;
        }
        final int INF = 1000000000;
        int[][] best = new int[n][];
        for (int idx = n - 1; idx >= 0; idx--) {
            int v = order[idx];
            int[] cur = new int[8];
            Arrays.fill(cur, INF);
            cur[own[v]] = 0;
            for (int c : adj.get(v)) {
                if (c == parent[v]) continue;
                List<int[]> options = new ArrayList<>();
                if (onRoute[c]) {
                    for (int m = 0; m < 8; m++) if (best[c][m] < INF) options.add(new int[]{m, 1 + best[c][m]});
                } else {
                    options.add(new int[]{0, 0});
                    for (int m = 0; m < 8; m++) if (best[c][m] < INF) options.add(new int[]{m, 2 + best[c][m]});
                }
                int[] nw = new int[8];
                Arrays.fill(nw, INF);
                for (int a = 0; a < 8; a++) {
                    if (cur[a] >= INF) continue;
                    for (int[] o : options) {
                        int t = a | o[0];
                        if (cur[a] + o[1] < nw[t]) nw[t] = cur[a] + o[1];
                    }
                }
                cur = nw;
            }
            best[v] = cur;
        }
        int walk = best[finish][7];
        return walk >= INF ? -1 : 3 + walk;
    }
}
