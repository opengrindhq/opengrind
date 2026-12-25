class Solution {
    public int diameter(Node root) {
        List<Node> order = new ArrayList<>();
        Deque<Node> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            Node node = stack.pop();
            order.add(node);
            for (Node child : node.children) stack.push(child);
        }
        Map<Node, Integer> height = new HashMap<>();
        int best = 0;
        for (int i = order.size() - 1; i >= 0; i--) {
            Node node = order.get(i);
            int first = 0, second = 0;
            for (Node child : node.children) {
                int branch = height.get(child) + 1;
                if (branch > first) {
                    second = first;
                    first = branch;
                } else if (branch > second) {
                    second = branch;
                }
            }
            height.put(node, first);
            // bend: the longest path whose highest node is this one.
            int bend = first + second;
            best = Math.max(best, bend);
        }
        return best;
    }
}
