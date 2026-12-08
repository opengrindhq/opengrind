class Solution {
    public Node invert(Node root) {
        if (root == null) return null;
        if (root.isLeaf) {
            root.val = !root.val;
        } else {
            for (Node c : new Node[] {root.topLeft, root.topRight, root.bottomLeft, root.bottomRight}) invert(c);
        }
        return root;
    }
}
