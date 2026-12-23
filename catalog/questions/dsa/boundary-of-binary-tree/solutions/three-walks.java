class Solution {
    private void collectLeaves(TreeNode node, List<Integer> result) {
        if (node == null) return;
        boolean leaf = node.left == null && node.right == null;
        if (leaf) {
            result.add(node.val);
            return;
        }
        collectLeaves(node.left, result);
        collectLeaves(node.right, result);
    }

    public List<Integer> boundaryOfBinaryTree(TreeNode root) {
        List<Integer> result = new ArrayList<>();
        if (root == null) return result;
        result.add(root.val);

        // The left side, top down, up to its first leaf.
        TreeNode leftNode = root.left;
        while (leftNode != null && (leftNode.left != null || leftNode.right != null)) {
            result.add(leftNode.val);
            leftNode = leftNode.left != null ? leftNode.left : leftNode.right;
        }

        // The leaves, left to right. Starting below the root keeps a lone root from counting as a leaf.
        collectLeaves(root.left, result);
        collectLeaves(root.right, result);

        // The right side is met top down, so it is held in a list of its own and added in reverse.
        List<Integer> right = new ArrayList<>();
        TreeNode rightNode = root.right;
        while (rightNode != null && (rightNode.left != null || rightNode.right != null)) {
            right.add(rightNode.val);
            rightNode = rightNode.right != null ? rightNode.right : rightNode.left;
        }
        Collections.reverse(right);
        result.addAll(right);
        return result;
    }
}
