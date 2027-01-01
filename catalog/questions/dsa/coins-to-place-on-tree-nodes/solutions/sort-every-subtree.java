class Solution {
    public long[] placedCoins(int[][] edges, int[] cost) {
        int n = cost.length;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        // Walk from the root: a node's children are its neighbours without its parent.
        List<List<Integer>> children = adj;
        Deque<Integer> todo = new ArrayDeque<>();
        todo.push(0);
        while (!todo.isEmpty()) {
            int v = todo.pop();
            for (int w : children.get(v)) {
                children.get(w).remove(Integer.valueOf(v));
                todo.push(w);
            }
        }
        long[] coins = new long[n];
        for (int u = 0; u < n; u++) {
            List<Integer> subtree = new ArrayList<>();
            subtree.add(u);
            // The list grows as it is read, until nothing is left below.
            for (int at = 0; at < subtree.size(); at++) {
                subtree.addAll(children.get(subtree.get(at)));
            }
            List<Integer> ranked = new ArrayList<>(subtree);
            ranked.sort(Comparator.comparingInt(x -> cost[x]));
            int size = ranked.size();
            long best = 1;
            if (size >= 3) {
                List<Integer> low = ranked.subList(0, 2);
                List<Integer> top = ranked.subList(size - 3, size);
                long third = cost[top.get(0)], second = cost[top.get(1)], largest = cost[top.get(2)];
                long smallest = cost[low.get(0)], nextSmallest = cost[low.get(1)];
                long productTop = largest * second * third;
                long productMixed = largest * smallest * nextSmallest;
                List<Integer> triple = productTop >= productMixed ? top : List.of(low.get(0), low.get(1), top.get(2));
                best = Math.max(0, (long) cost[triple.get(0)] * cost[triple.get(1)] * cost[triple.get(2)]);
            }
            coins[u] = best;
        }
        return coins;
    }
}
