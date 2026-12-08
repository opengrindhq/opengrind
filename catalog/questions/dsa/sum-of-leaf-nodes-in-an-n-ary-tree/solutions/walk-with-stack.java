class Solution {
    public int sumLeafNodes(Node root) {
        if (root == null) return 0;
        int total = 0;
        Deque<Node> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            Node node = stack.pop();
            if (node.children.isEmpty()) {
                total += node.val;
            } else {
                for (Node child : node.children) stack.push(child);
            }
        }
        return total;
    }
}
