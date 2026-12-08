class Solution {
    public int[] postorder(Node root) {
        if (root == null) return new int[0];
        Deque<Integer> out = new ArrayDeque<>();
        Deque<Node> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            Node node = stack.pop();
            out.addFirst(node.val);
            for (Node child : node.children) stack.push(child);
        }
        return out.stream().mapToInt(Integer::intValue).toArray();
    }
}
