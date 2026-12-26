class Solution {
    public int diameter(Node root) {
        List<Node> nodes = new ArrayList<>();
        Map<Node, List<Node>> adjacent = new HashMap<>();
        Deque<Node> stack = new ArrayDeque<>();
        stack.push(root);
        adjacent.put(root, new ArrayList<>());
        while (!stack.isEmpty()) {
            Node node = stack.pop();
            nodes.add(node);
            for (Node child : node.children) {
                adjacent.put(child, new ArrayList<>());
                adjacent.get(child).add(node);
                adjacent.get(node).add(child);
                stack.push(child);
            }
        }
        int best = 0;
        for (Node start : nodes) {
            Map<Node, Integer> dist = new HashMap<>();
            dist.put(start, 0);
            Deque<Node> queue = new ArrayDeque<>();
            queue.add(start);
            // far: the edges from start to the node farthest from it.
            int far = 0;
            while (!queue.isEmpty()) {
                Node current = queue.poll();
                far = Math.max(far, dist.get(current));
                for (Node nxt : adjacent.get(current)) {
                    if (!dist.containsKey(nxt)) {
                        dist.put(nxt, dist.get(current) + 1);
                        queue.add(nxt);
                    }
                }
            }
            best = Math.max(best, far);
        }
        return best;
    }
}
