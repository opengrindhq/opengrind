class Solution {
    public int largestBstSize(TreeNode root) {
        ArrayList<TreeNode> nodes = new ArrayList<>();
        ArrayDeque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            nodes.add(node);
            if (node.left != null) stack.push(node.left);
            if (node.right != null) stack.push(node.right);
        }
        int best = 0;
        for (TreeNode top : nodes) {
            // In-order values of this subtree; a search tree gives strictly increasing values.
            ArrayList<Integer> values = new ArrayList<>();
            ArrayDeque<TreeNode> path = new ArrayDeque<>();
            TreeNode cur = top;
            while (!path.isEmpty() || cur != null) {
                while (cur != null) {
                    path.push(cur);
                    cur = cur.left;
                }
                cur = path.pop();
                values.add(cur.val);
                cur = cur.right;
            }
            boolean rising = true;
            for (int i = 0; i + 1 < values.size(); i++) {
                if (values.get(i) >= values.get(i + 1)) rising = false;
            }
            if (rising) best = Math.max(best, values.size());
        }
        return best;
    }
}
