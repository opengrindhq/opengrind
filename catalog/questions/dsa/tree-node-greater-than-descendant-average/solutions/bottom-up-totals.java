class Solution {
    public String isStable(int[] values, int[] parent) {
        int n = values.length;
        List<List<Integer>> children = new ArrayList<>();
        for (int i = 0; i < n; i++) children.add(new ArrayList<>());
        int root = -1;
        for (int i = 0; i < n; i++) {
            if (parent[i] == -1) root = i;
            else children.get(parent[i]).add(i);
        }

        // An order that lists every parent before its children.
        int[] order = new int[n];
        int filled = 0;
        Deque<Integer> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            int v = stack.pop();
            order[filled++] = v;
            for (int c : children.get(v)) stack.push(c);
        }

        // A subtree is a node and everything below it. Each one starts as the node alone.
        long[] subtreeSum = new long[n];
        long[] subtreeCount = new long[n];
        for (int i = 0; i < n; i++) {
            subtreeSum[i] = values[i];
            subtreeCount[i] = 1;
        }
        for (int k = n - 1; k >= 0; k--) {
            int u = order[k];
            // The children have already handed up their subtrees. Leave the node itself out.
            long sumBelow = subtreeSum[u] - values[u];
            long countBelow = subtreeCount[u] - 1;
            long scaled = values[u] * countBelow; // compared with the sum, so nothing is divided
            if (countBelow > 0 && scaled <= sumBelow) return "UNSTABLE";
            if (u != root) {
                subtreeSum[parent[u]] += subtreeSum[u];
                subtreeCount[parent[u]] += subtreeCount[u];
            }
        }
        return "STABLE";
    }
}
