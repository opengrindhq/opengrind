class Solution {
    private TreeNode first;
    private TreeNode second;
    private TreeNode previous;

    public void recoverTree(TreeNode root) {
        first = null;
        second = null;
        previous = null;
        TreeNode node = root;
        while (node != null) {
            if (node.left == null) {
                visit(node);
                node = node.right;
            } else {
                TreeNode predecessor = node.left;
                while (predecessor.right != null && predecessor.right != node) {
                    predecessor = predecessor.right;
                }
                if (predecessor.right == null) {
                    predecessor.right = node;
                    node = node.left;
                } else {
                    predecessor.right = null;
                    visit(node);
                    node = node.right;
                }
            }
        }
        if (first != null && second != null) {
            int swapped = first.val;
            first.val = second.val;
            second.val = swapped;
        }
    }

    private void visit(TreeNode node) {
        if (previous != null && previous.val > node.val) {
            if (first == null) first = previous;
            second = node;
        }
        previous = node;
    }
}
