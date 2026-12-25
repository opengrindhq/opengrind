import java.util.*;

class Solution {
    // The nodes the latest search looked at.
    private final List<TreeNode> seen = new ArrayList<>();

    public TreeNode pruneTree(TreeNode root) {
        return prune(root);
    }

    // Is there a 1 in this subtree? The search stops at the first one it meets.
    private boolean hasOne(TreeNode node) {
        if (node == null) return false;
        seen.add(node);
        return node.val == 1 || hasOne(node.left) || hasOne(node.right);
    }

    // Returns the node if its subtree holds a 1, otherwise null.
    private TreeNode prune(TreeNode node) {
        if (node == null) return null;
        seen.clear();
        boolean found = hasOne(node);
        if (!found) return null;
        node.left = prune(node.left);
        node.right = prune(node.right);
        return node;
    }
}
