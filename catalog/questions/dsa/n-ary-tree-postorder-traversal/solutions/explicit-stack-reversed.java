class Solution {
    public int[] postorder(Node root) {
        if (root == null) return new int[0];
        List<Integer> out = new ArrayList<>();
        Deque<Node> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            Node node = stack.pop();
            out.add(node.val);
            for (Node child : node.children) stack.push(child);  // the last child is on top, so it is taken next
        }
        int[] result = new int[out.size()];
        for (int i = 0; i < result.length; i++) result[i] = out.get(result.length - 1 - i);
        return result;
    }
}
