class Solution {
    public int maxDepth(Node root) {
        if (root == null) return 0;
        int best = 0;
        Deque<Node> nodes = new ArrayDeque<>();
        Deque<Integer> depths = new ArrayDeque<>();
        nodes.push(root);
        depths.push(1);
        while (!nodes.isEmpty()) {
            Node node = nodes.pop();
            int depth = depths.pop();
            best = Math.max(best, depth);
            for (Node child : node.children) {
                nodes.push(child);
                depths.push(depth + 1);
            }
        }
        return best;
    }
}
