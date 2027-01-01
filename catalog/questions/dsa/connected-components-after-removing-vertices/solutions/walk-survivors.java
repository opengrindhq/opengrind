class Solution {
    public List<List<Integer>> componentsAfterRemoval(int n, int[][] edges, int[] invaders) {
        boolean[] gone = new boolean[n];
        for (int v : invaders) gone[v] = true;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            if (!gone[e[0]] && !gone[e[1]]) {
                adj.get(e[0]).add(e[1]);
                adj.get(e[1]).add(e[0]);
            }
        }
        boolean[] seen = new boolean[n];
        List<List<Integer>> result = new ArrayList<>();
        for (int start = 0; start < n; start++) {
            if (gone[start] || seen[start]) continue;
            seen[start] = true;
            Deque<Integer> stack = new ArrayDeque<>();
            stack.push(start);
            List<Integer> group = new ArrayList<>();
            while (!stack.isEmpty()) {
                int x = stack.pop();
                group.add(x);
                for (int y : adj.get(x)) {
                    if (!seen[y]) {
                        seen[y] = true;
                        stack.push(y);
                    }
                }
            }
            Collections.sort(group);
            result.add(group);
        }
        return result;
    }
}
