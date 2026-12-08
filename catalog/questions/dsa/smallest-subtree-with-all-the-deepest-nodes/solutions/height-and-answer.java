class Solution {
    public TreeNode subtreeWithAllDeepest(TreeNode root) {
        return walk(root).node;
    }

    // Returns the height of this subtree, and the root of the smallest subtree holding all its deepest nodes.
    private Result walk(TreeNode node) {
        if (node == null) return new Result(0, null);
        Result left = walk(node.left);
        Result right = walk(node.right);
        if (left.height > right.height) return new Result(left.height + 1, left.node);
        if (right.height > left.height) return new Result(right.height + 1, right.node);
        // Both sides reach the same depth, so only this node holds all the deepest nodes.
        return new Result(left.height + 1, node);
    }

    private static class Result {
        final int height;
        final TreeNode node;

        Result(int height, TreeNode node) {
            this.height = height;
            this.node = node;
        }
    }
}
