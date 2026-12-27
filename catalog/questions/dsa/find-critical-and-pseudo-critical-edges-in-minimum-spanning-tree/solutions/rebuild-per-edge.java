class Solution {
    public List<List<Integer>> findCriticalAndPseudoCriticalEdges(int n, int[][] edges) {
        Integer[] order = new Integer[edges.length];
        for (int i = 0; i < edges.length; i++) {
            order[i] = i;
        }
        Arrays.sort(order, (x, y) -> edges[x][2] - edges[y][2]);

        long base = weight(n, cheapest(n, edges, order, -1, -1));
        List<Integer> critical = new ArrayList<>();
        List<Integer> pseudo = new ArrayList<>();
        for (int i = 0; i < edges.length; i++) {
            List<int[]> without = cheapest(n, edges, order, i, -1);
            long weightWithout = weight(n, without);
            if (weightWithout > base) {
                critical.add(i);
                continue;
            }
            List<int[]> forced = cheapest(n, edges, order, -1, i);
            long weightForced = weight(n, forced);
            if (weightForced == base) {
                pseudo.add(i);
            }
        }
        return Arrays.asList(critical, pseudo);
    }

    // The edges of a cheapest tree that leaves out `skip`, and that starts with `first` if given.
    private List<int[]> cheapest(int n, int[][] edges, Integer[] order, int skip, int first) {
        int[] parent = new int[n];
        for (int i = 0; i < n; i++) {
            parent[i] = i;
        }
        List<int[]> kept = new ArrayList<>();
        if (first >= 0) {
            parent[find(parent, edges[first][0])] = find(parent, edges[first][1]);
            kept.add(edges[first]);
        }
        for (int i : order) {
            if (i == skip || i == first) {
                continue;
            }
            int ra = find(parent, edges[i][0]), rb = find(parent, edges[i][1]);
            if (ra != rb) {
                parent[ra] = rb;
                kept.add(edges[i]);
            }
        }
        return kept;
    }

    // Fewer than n - 1 edges can't connect every vertex, so that is no tree at all.
    private long weight(int n, List<int[]> tree) {
        if (tree.size() < n - 1) {
            return Long.MAX_VALUE;
        }
        long sum = 0;
        for (int[] edge : tree) {
            sum += edge[2];
        }
        return sum;
    }

    private int find(int[] parent, int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }
}
