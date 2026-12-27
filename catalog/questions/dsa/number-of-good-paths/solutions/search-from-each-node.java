class Solution {
    public int numberOfGoodPaths(int[] vals, int[][] edges) {
        int n = vals.length;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        // Every single node counts. Each pair of equal nodes is counted once, from the end with the smaller index.
        int total = n;
        for (int start = 0; start < n; start++) {
            int limit = vals[start];
            List<Integer> partners = new ArrayList<>();
            boolean[] seen = new boolean[n];
            seen[start] = true;
            Deque<Integer> stack = new ArrayDeque<>();
            stack.push(start);
            while (!stack.isEmpty()) {
                int u = stack.pop();
                if (u > start && vals[u] == limit) partners.add(u);
                for (int v : adj.get(u)) {
                    // Never enter a node bigger than the start: a path through it can't be good.
                    if (!seen[v] && vals[v] <= limit) {
                        seen[v] = true;
                        stack.push(v);
                    }
                }
            }
            total += partners.size();
        }
        return total;
    }
}
