class Solution {
    public int maxAncestorDiff(TreeNode root) {
        // For every node, compare it with every node below it.
        int best = 0;
        List<TreeNode> stack = new ArrayList<>();
        stack.add(root);
        while (!stack.isEmpty()) {
            TreeNode top = stack.remove(stack.size() - 1);
            // An ArrayList, because this list holds null for a missing child.
            List<TreeNode> below = new ArrayList<>();
            below.add(top.left);
            below.add(top.right);
            while (!below.isEmpty()) {
                TreeNode node = below.remove(below.size() - 1);
                if (node != null) {
                    int gap = Math.abs(top.val - node.val);
                    best = Math.max(best, gap);
                    below.add(node.left);
                    below.add(node.right);
                }
            }
            if (top.left != null) stack.add(top.left);
            if (top.right != null) stack.add(top.right);
        }
        return best;
    }
}
