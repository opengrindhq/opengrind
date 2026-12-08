class Solution {
    public int[] dataTransferOrder(int[] values, int[] parents, int[][] queries) {
        int n = values.length;
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int child = 0; child < n; child++) {
            int parent = parents[child];
            if (parent >= 0) {
                adj.get(child).add(parent);
                adj.get(parent).add(child);
            }
        }
        for (List<Integer> nbrs : adj) {
            nbrs.sort((a, b) -> Integer.compare(values[a], values[b]));
        }
        int[][] orders = new int[n][];
        int[] answers = new int[queries.length];
        for (int qi = 0; qi < queries.length; qi++) {
            int start = queries[qi][0], k = queries[qi][1];
            if (orders[start] == null) {
                List<Integer> order = new ArrayList<>();
                Deque<int[]> stack = new ArrayDeque<>();
                stack.push(new int[]{start, -1});
                while (!stack.isEmpty()) {
                    int[] top = stack.pop();
                    int node = top[0], cameFrom = top[1];
                    order.add(values[node]);
                    List<Integer> nbrs = adj.get(node);
                    for (int i = nbrs.size() - 1; i >= 0; i--) {
                        int nxt = nbrs.get(i);
                        if (nxt != cameFrom) stack.push(new int[]{nxt, node});
                    }
                }
                orders[start] = order.stream().mapToInt(Integer::intValue).toArray();
            }
            answers[qi] = orders[start][k - 1];
        }
        return answers;
    }
}
