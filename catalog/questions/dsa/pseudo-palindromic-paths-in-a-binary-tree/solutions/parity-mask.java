class Solution {
    public int pseudoPalindromicPaths(TreeNode root) {
        int count = 0;
        // Each entry is a node and the odd-count digits above it, one bit per digit.
        Deque<TreeNode> nodes = new ArrayDeque<>();
        Deque<Integer> masks = new ArrayDeque<>();
        nodes.push(root);
        masks.push(0);
        while (!nodes.isEmpty()) {
            TreeNode node = nodes.pop();
            int odd = masks.pop() ^ (1 << node.val);
            if (node.left == null && node.right == null) {
                if ((odd & (odd - 1)) == 0) count++;  // zero bits or one bit set
            } else {
                if (node.left != null) {
                    nodes.push(node.left);
                    masks.push(odd);
                }
                if (node.right != null) {
                    nodes.push(node.right);
                    masks.push(odd);
                }
            }
        }
        return count;
    }
}
