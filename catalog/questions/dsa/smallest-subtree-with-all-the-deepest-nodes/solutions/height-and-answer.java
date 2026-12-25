class Solution {
    public TreeNode subtreeWithAllDeepest(TreeNode root) {
        return walk(root).top;
    }

    // Returns the height, the nodes on the longest way down from node, and the top, the root of
    // the smallest subtree that holds all the deepest nodes at or below node.
    private Result walk(TreeNode node) {
        if (node == null) return new Result(0, null);
        Result left = walk(node.left);
        Result right = walk(node.right);
        TreeNode top;
        if (left.height > right.height) {
            top = left.top;
        } else if (right.height > left.height) {
            top = right.top;
        } else {
            // Both sides reach the same depth, so only this node holds all the deepest nodes.
            top = node;
        }
        int height = 1 + Math.max(left.height, right.height);
        return new Result(height, top);
    }

    private static class Result {
        final int height;
        final TreeNode top;

        Result(int height, TreeNode top) {
            this.height = height;
            this.top = top;
        }
    }
}
