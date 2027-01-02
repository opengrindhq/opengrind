class Solution {
    public int[] longestSpecialPath(int[][] edges, int[] nums) {
        int n = nums.length;
        List<List<int[]>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        for (int[] e : edges) {
            adj.get(e[0]).add(new int[]{e[1], e[2]});
            adj.get(e[1]).add(new int[]{e[0], e[2]});
        }
        int maxValue = 0;
        for (int x : nums) maxValue = Math.max(maxValue, x);
        List<List<Integer>> copies = new ArrayList<>();  // value -> depths of its copies on the current path
        for (int x = 0; x <= maxValue; x++) copies.add(new ArrayList<>());
        int[] parent = new int[n], savedTriple = new int[n];
        Arrays.fill(parent, -1);
        long[] dist = new long[n];
        List<Integer> path = new ArrayList<>();  // the nodes from the root down to the current node, one at each depth
        TreeSet<Integer> pairLimits = new TreeSet<>();  // for each value on the path at least twice, the depth of its second-latest copy
        int tripleLimit = -1;
        long bestLen = -1;
        int bestNodes = 0;
        // An entry v below n enters node v; an entry v + n leaves it.
        ArrayDeque<Integer> stack = new ArrayDeque<>();
        stack.push(0);
        while (!stack.isEmpty()) {
            int item = stack.pop();
            if (item >= n) {
                int v = item - n;
                path.remove(path.size() - 1);
                List<Integer> lst = copies.get(nums[v]);
                lst.remove(lst.size() - 1);
                int k = lst.size();
                if (k >= 1) pairLimits.remove(lst.get(k - 1));
                if (k >= 2) pairLimits.add(lst.get(k - 2));
                tripleLimit = savedTriple[v];
                continue;
            }
            int v = item;
            int d = path.size();  // v's depth
            path.add(v);
            List<Integer> lst = copies.get(nums[v]);
            int k = lst.size();
            savedTriple[v] = tripleLimit;
            if (k >= 2) {
                pairLimits.remove(lst.get(k - 2));
                tripleLimit = Math.max(tripleLimit, lst.get(k - 2));
            }
            if (k >= 1) pairLimits.add(lst.get(k - 1));
            lst.add(d);
            int secondPair = -1;
            if (pairLimits.size() >= 2) secondPair = pairLimits.lower(pairLimits.last());
            int low = Math.max(tripleLimit, secondPair) + 1;
            int top = path.get(low);  // the highest node a special path down to v can start from
            long length = dist[v] - dist[top];
            int nodes = d - low + 1;
            if (length > bestLen || (length == bestLen && nodes < bestNodes)) {
                bestLen = length;
                bestNodes = nodes;
            }
            stack.push(v + n);
            for (int[] e : adj.get(v)) {
                int u = e[0];
                if (u != parent[v]) {
                    parent[u] = v;
                    dist[u] = dist[v] + e[1];
                    stack.push(u);
                }
            }
        }
        return new int[]{(int) bestLen, bestNodes};
    }
}
