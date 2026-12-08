class Solution {
    public boolean checkChildrenSum(TreeNode root) {
        ArrayList<TreeNode> queue = new ArrayList<>();
        queue.add(root);
        for (int i = 0; i < queue.size(); i++) {
            TreeNode node = queue.get(i);
            if (node.left == null && node.right == null) continue; // leaves have nothing to check
            int total = 0;
            if (node.left != null) {
                total += node.left.val;
                queue.add(node.left);
            }
            if (node.right != null) {
                total += node.right.val;
                queue.add(node.right);
            }
            if (node.val != total) return false;
        }
        return true;
    }
}
