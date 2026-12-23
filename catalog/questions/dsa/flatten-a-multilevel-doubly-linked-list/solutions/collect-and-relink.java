class Solution {
    public Node flatten(Node head) {
        // Visit every node in the new order: a node, then its child list in full, then the node after it.
        List<Node> order = new ArrayList<>();
        List<Node> stack = new ArrayList<>();
        stack.add(head);
        int placed = 0;
        while (!stack.isEmpty()) {
            Node node = stack.remove(stack.size() - 1);
            if (node == null) continue;
            order.add(node);
            stack.add(node.next);
            stack.add(node.child);  // on top, so it is taken first
            placed++;
        }
        for (int i = 0; i < placed; i++) {
            Node node = order.get(i);
            node.child = null;
            node.prev = i > 0 ? order.get(i - 1) : null;
            node.next = i + 1 < placed ? order.get(i + 1) : null;
        }
        return placed > 0 ? order.get(0) : null;
    }
}
