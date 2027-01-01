class Solution {
    public boolean[] alternatingPathQueries(int[] heights, int[] edges, int[] queries) {
        int n = heights.length;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int i = 0; i < edges.length; i += 2) {
            adj.get(edges[i]).add(edges[i + 1]);
            adj.get(edges[i + 1]).add(edges[i]);
        }

        // Root the tree at city 0, so every other city has one parent to climb to.
        int[] parent = new int[n], depth = new int[n];
        Arrays.fill(parent, -1);
        List<Integer> order = new ArrayList<>();
        order.add(0);
        for (int k = 0; k < order.size(); k++) {
            int v = order.get(k);
            for (int w : adj.get(v)) {
                if (w != parent[v]) {
                    parent[w] = v;
                    depth[w] = depth[v] + 1;
                    order.add(w);
                }
            }
        }

        boolean[] answers = new boolean[queries.length / 3];
        int count = 0;
        for (int q = 0; q < queries.length; q += 3) {
            int kind = queries[q], x = queries[q + 1], y = queries[q + 2];
            if (kind == 1) {
                heights[x] = y;
                continue;
            }
            // Climb from both ends, always from the deeper one, until they meet.
            List<Integer> front = new ArrayList<>(), back = new ArrayList<>();
            front.add(x);
            while (x != y) {
                if (depth[x] >= depth[y]) {
                    x = parent[x];
                    front.add(x);
                } else {
                    back.add(y);
                    y = parent[y];
                }
            }
            // back was collected from the far end, so turn it round.
            List<Integer> path = new ArrayList<>(front);
            for (int k = back.size() - 1; k >= 0; k--) path.add(back.get(k));
            boolean ok = true;
            int last = 0;
            for (int i = 1; i < path.size(); i++) {
                int prev = path.get(i - 1), here = path.get(i);
                int step = Integer.compare(heights[here], heights[prev]);
                if (step == 0 || step == last) {
                    ok = false;
                    break;
                }
                last = step;
            }
            answers[count++] = ok;
        }
        return Arrays.copyOf(answers, count);
    }
}
