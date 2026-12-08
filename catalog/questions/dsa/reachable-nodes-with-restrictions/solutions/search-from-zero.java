class Solution {
    public int reachableNodes(int n, int[][] edges, int[] restricted) {
        boolean[] blocked = new boolean[n];
        for (int r : restricted) blocked[r] = true;

        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }

        boolean[] seen = new boolean[n];
        seen[0] = true;
        Deque<Integer> stack = new ArrayDeque<>();
        stack.push(0);
        int count = 0;
        while (!stack.isEmpty()) {
            int node = stack.pop();
            count++;
            for (int nxt : adj.get(node)) {
                // A node is pushed once, and never if it is blocked.
                if (!seen[nxt] && !blocked[nxt]) {
                    seen[nxt] = true;
                    stack.push(nxt);
                }
            }
        }
        return count;
    }
}
