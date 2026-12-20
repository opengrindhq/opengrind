class Solution {
    // Every value in the subtree below this node, found without recursion.
    private List<Integer> under(TreeNode node) {
        List<Integer> out = new ArrayList<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(node);
        while (!stack.isEmpty()) {
            TreeNode cur = stack.pop();
            out.add(cur.val);
            if (cur.left != null) stack.push(cur.left);
            if (cur.right != null) stack.push(cur.right);
        }
        return out;
    }

    public boolean isValidBst(TreeNode root) {
        // An ArrayDeque refuses null, so the list of nodes still to check is a plain list.
        List<TreeNode> nodes = new ArrayList<>();
        nodes.add(root);
        while (!nodes.isEmpty()) {
            TreeNode node = nodes.remove(nodes.size() - 1);
            if (node == null) continue;
            if (node.left != null && Collections.max(under(node.left)) >= node.val) return false;
            if (node.right != null && Collections.min(under(node.right)) <= node.val) return false;
            nodes.add(node.left);
            nodes.add(node.right);
        }
        return true;
    }
}
