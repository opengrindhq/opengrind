class Solution {
    public List<List<Integer>> getAncestors(int n, int[][] edges) {
        List<List<Integer>> children = new ArrayList<>();
        for (int i = 0; i < n; i++) children.add(new ArrayList<>());
        for (int[] e : edges) children.get(e[0]).add(e[1]);
        List<List<Integer>> answer = new ArrayList<>();
        for (int v = 0; v < n; v++) {
            List<Integer> row = new ArrayList<>();
            for (int u = 0; u < n; u++) {
                if (u == v) continue;
                // Search forward from u, and see whether v is reached.
                boolean[] seen = new boolean[n];
                seen[u] = true;
                Deque<Integer> stack = new ArrayDeque<>();
                stack.push(u);
                boolean found = false;
                while (!stack.isEmpty() && !found) {
                    int node = stack.pop();
                    for (int c : children.get(node)) {
                        if (c == v) {
                            found = true;
                            break;
                        }
                        if (!seen[c]) {
                            seen[c] = true;
                            stack.push(c);
                        }
                    }
                }
                if (found) row.add(u);
            }
            answer.add(row);
        }
        return answer;
    }
}
