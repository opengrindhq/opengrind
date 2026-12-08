class Solution {
    public Node cloneTree(Node root) {
        if (root == null) return null;
        Node copyRoot = new Node(root.val, new ArrayList<>());
        Deque<Node[]> stack = new ArrayDeque<>();
        stack.push(new Node[]{root, copyRoot});
        while (!stack.isEmpty()) {
            Node[] top = stack.pop();
            Node original = top[0];
            Node copy = top[1];
            for (Node child : original.children) {
                Node childCopy = new Node(child.val, new ArrayList<>());
                copy.children.add(childCopy);
                stack.push(new Node[]{child, childCopy});
            }
        }
        return copyRoot;
    }
}
