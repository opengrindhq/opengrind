class Solution {
    public List<List<Integer>> findCriticalAndPseudoCriticalEdges(int n, int[][] edges) {
        Integer[] order = new Integer[edges.length];
        for (int i = 0; i < edges.length; i++) {
            order[i] = i;
        }
        Arrays.sort(order, (x, y) -> edges[x][2] - edges[y][2]);

        long base = cheapest(n, edges, order, -1, -1);
        List<Integer> critical = new ArrayList<>();
        List<Integer> pseudo = new ArrayList<>();
        for (int i = 0; i < edges.length; i++) {
            if (cheapest(n, edges, order, i, -1) > base) {
                critical.add(i);
            } else if (cheapest(n, edges, order, -1, i) == base) {
                pseudo.add(i);
            }
        }
        return Arrays.asList(critical, pseudo);
    }

    // Total weight of a spanning tree that leaves out `skip`, and that starts with `first` if given.
    private long cheapest(int n, int[][] edges, Integer[] order, int skip, int first) {
        int[] parent = new int[n];
        for (int i = 0; i < n; i++) {
            parent[i] = i;
        }
        long total = 0;
        int used = 0;
        if (first >= 0) {
            parent[find(parent, edges[first][0])] = find(parent, edges[first][1]);
            total += edges[first][2];
            used++;
        }
        for (int i : order) {
            if (i == skip || i == first) {
                continue;
            }
            int ra = find(parent, edges[i][0]), rb = find(parent, edges[i][1]);
            if (ra != rb) {
                parent[ra] = rb;
                total += edges[i][2];
                used++;
            }
        }
        return used == n - 1 ? total : Long.MAX_VALUE;
    }

    private int find(int[] parent, int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }
}
