class Solution {
    public int collectBalls(String colours, int[][] edges, int start, int finish) {
        int n = colours.length();
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }

        // Root the tree at finish: parent[v] is the next step towards finish.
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

        // The route from start up to finish: its edges are walked once.
        boolean[] onRoute = new boolean[n];
        for (int v = start; v != -1; v = parent[v]) onRoute[v] = true;

        final int INF = 1000000000;
        // best[v][s]: fewest edges walked inside v's branch to collect exactly the colour set s.
        // At first a branch is only its top node, whose colour takes no walking.
        int[][] best = new int[n][8];
        for (int v = 0; v < n; v++) {
            char colour = colours.charAt(v);
            int bit = colour == 'R' ? 1 : (colour == 'G' ? 2 : 4);
            Arrays.fill(best[v], INF);
            best[v][bit] = 0;
        }

        // Join every branch into its parent's, from the bottom up.
        for (int i = n - 1; i > 0; i--) {
            int c = order[i];
            int v = parent[c];
            int step;
            int[] joined;
            if (onRoute[c]) {
                step = 1;
                joined = new int[8];
                Arrays.fill(joined, INF);   // the route has to be walked
            } else {
                step = 2;
                joined = best[v].clone();   // a side branch may be skipped
            }
            for (int have = 0; have < 8; have++) {
                if (best[v][have] == INF) continue;
                for (int more = 0; more < 8; more++) {
                    int walk = best[v][have] + step + best[c][more];
                    if (walk < joined[have | more]) joined[have | more] = walk;
                }
            }
            best[v] = joined;
        }

        int walk = best[finish][7];
        return walk == INF ? -1 : walk + 3;
    }
}
