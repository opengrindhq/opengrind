class Solution {
    private void collectLeaves(TreeNode node, List<Integer> out) {
        if (node == null) return;
        if (node.left == null && node.right == null) {
            out.add(node.val);
            return;
        }
        collectLeaves(node.left, out);
        collectLeaves(node.right, out);
    }

    public List<Integer> boundaryOfBinaryTree(TreeNode root) {
        List<Integer> result = new ArrayList<>();
        if (root == null) return result;
        result.add(root.val);

        TreeNode node = root.left;
        while (node != null && (node.left != null || node.right != null)) {
            result.add(node.val);
            node = node.left != null ? node.left : node.right;
        }

        collectLeaves(root.left, result);
        collectLeaves(root.right, result);

        List<Integer> right = new ArrayList<>();
        node = root.right;
        while (node != null && (node.left != null || node.right != null)) {
            right.add(node.val);
            node = node.right != null ? node.right : node.left;
        }
        Collections.reverse(right);
        result.addAll(right);
        return result;
    }
}
