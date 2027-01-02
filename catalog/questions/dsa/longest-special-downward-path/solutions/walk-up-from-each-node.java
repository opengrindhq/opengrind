class Solution {
    public int[] longestSpecialPath(int[][] edges, int[] nums) {
        int n = nums.length;
        List<List<int[]>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(new int[]{e[1], e[2]});
            adj.get(e[1]).add(new int[]{e[0], e[2]});
        }
        int[] parent = new int[n];
        Arrays.fill(parent, -1);
        long[] dist = new long[n];  // length from the root down to the node
        List<Integer> order = new ArrayList<>();
        order.add(0);
        for (int i = 0; i < order.size(); i++) {
            int v = order.get(i);
            for (int[] e : adj.get(v)) {
                int u = e[0];
                if (u != parent[v]) {
                    parent[u] = v;
                    dist[u] = dist[v] + e[1];
                    order.add(u);
                }
            }
        }

        long bestLen = 0;
        int bestNodes = 1;
        for (int v = 0; v < n; v++) {
            Map<Integer, Integer> counts = new HashMap<>();
            int twice = 0;  // how many values this walk has met twice
            List<Integer> path = new ArrayList<>();  // the nodes of the longest special path ending at v, from v up
            int node = v;
            while (node != -1) {
                int value = nums[node];
                int count = counts.merge(value, 1, Integer::sum);
                if (count == 2) twice++;
                if (count == 3 || twice == 2) break;
                path.add(node);
                node = parent[node];
            }
            int top = path.get(path.size() - 1);
            long length = dist[v] - dist[top];
            int nodes = path.size();
            if (length > bestLen || (length == bestLen && nodes < bestNodes)) {
                bestLen = length;
                bestNodes = nodes;
            }
        }
        return new int[]{(int) bestLen, bestNodes};
    }
}
