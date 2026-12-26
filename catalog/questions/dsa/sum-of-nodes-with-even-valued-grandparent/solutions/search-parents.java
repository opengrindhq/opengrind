class Solution {
    private TreeNode root;
    private int looks;  // how many nodes all the searches looked at

    private TreeNode parentOf(TreeNode child) {
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            looks++;
            if (node.left == child || node.right == child) {
                return node;
            }
            for (TreeNode below : new TreeNode[]{node.left, node.right}) {
                if (below != null) {
                    stack.push(below);
                }
            }
        }
        return null;
    }

    public int sumEvenGrandparent(TreeNode root) {
        this.root = root;
        looks = 0;
        int total = 0;
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            TreeNode parent = parentOf(node);
            TreeNode grand = parent != null ? parentOf(parent) : null;
            if (grand != null && grand.val % 2 == 0) {
                total += node.val;
            }
            for (TreeNode child : new TreeNode[]{node.left, node.right}) {
                if (child != null) {
                    stack.push(child);
                }
            }
        }
        return total;
    }
}
