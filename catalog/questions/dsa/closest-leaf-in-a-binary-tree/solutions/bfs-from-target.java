class Solution {
    public int findClosestLeaf(TreeNode root, int k) {
        // Link each node to its parent, so the search can go up as well as down.
        Map<TreeNode, TreeNode> parent = new HashMap<>();
        TreeNode target = null;
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            if (node.val == k) target = node;
            for (TreeNode child : new TreeNode[]{node.left, node.right}) {
                if (child != null) {
                    parent.put(child, node);
                    stack.push(child);
                }
            }
        }
        Set<TreeNode> seen = new HashSet<>();
        seen.add(target);
        List<TreeNode> level = new ArrayList<>();
        level.add(target);
        while (true) {
            int best = -1;
            for (TreeNode node : level) {
                if (node.left == null && node.right == null && (best == -1 || node.val < best)) best = node.val;
            }
            if (best != -1) return best;
            List<TreeNode> next = new ArrayList<>();
            for (TreeNode node : level) {
                for (TreeNode near : new TreeNode[]{node.left, node.right, parent.get(node)}) {
                    if (near != null && seen.add(near)) next.add(near);
                }
            }
            level = next;
        }
    }
}
