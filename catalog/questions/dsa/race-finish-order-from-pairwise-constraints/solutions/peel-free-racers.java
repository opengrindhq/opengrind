class Solution {
    public int[] finishOrder(int n, int[][] pairs) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        int[] indeg = new int[n];
        for (int[] p : pairs) {
            adj.get(p[0]).add(p[1]);
            indeg[p[1]]++;
        }
        Deque<Integer> free = new ArrayDeque<>();
        for (int i = 0; i < n; i++) if (indeg[i] == 0) free.push(i);
        boolean forced = true;
        List<Integer> order = new ArrayList<>();
        while (!free.isEmpty()) {
            if (free.size() > 1) forced = false;
            int node = free.pop();
            order.add(node);
            for (int nxt : adj.get(node)) {
                if (--indeg[nxt] == 0) free.push(nxt);
            }
        }
        if (order.size() < n) return new int[]{0, -1, -1};
        if (!forced) return new int[]{2, -1, -1};
        return new int[]{1, order.get(0), order.get(order.size() - 1)};
    }
}
