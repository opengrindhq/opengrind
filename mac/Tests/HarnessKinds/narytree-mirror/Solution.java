class Solution {
    public Node mirror(Node root) {
        if (root != null) {
            Collections.reverse(root.children);
            for (Node c : root.children) mirror(c);
        }
        return root;
    }
}
