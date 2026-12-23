class Solution {
    public int[] topologicalOrder(int[][] adj) {
        int n = adj.length;
        List<Integer> unplaced = new ArrayList<>();
        for (int u = 0; u < n; u++) unplaced.add(u);
        List<Integer> order = new ArrayList<>();
        while (!unplaced.isEmpty()) {
            boolean[] pointedAt = new boolean[n]; // does an unplaced node point to this one?
            for (int u : unplaced)
                for (int v : adj[u]) pointedAt[v] = true;
            List<Integer> held = new ArrayList<>();
            List<Integer> free = new ArrayList<>();
            for (int u : unplaced) (pointedAt[u] ? held : free).add(u);
            Integer node = free.get(0); // with no cycles, some node is always free
            order.add(node);
            unplaced.remove(node); // an Integer removes the value, not the position
        }
        return order.stream().mapToInt(Integer::intValue).toArray();
    }
}
