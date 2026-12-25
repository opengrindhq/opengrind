class Solution {
    public int findClosestLeaf(TreeNode root, int k) {
        // Link each node to its parent, so the search can go up as well as down.
        Map<TreeNode, TreeNode> parent = new HashMap<>();
        TreeNode target = null;
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode current = stack.pop();
            if (current.val == k) target = current;
            for (TreeNode child : new TreeNode[]{current.left, current.right}) {
                if (child != null) {
                    parent.put(child, current);
                    stack.push(child);
                }
            }
        }
        Set<TreeNode> seen = new HashSet<>();
        seen.add(target);
        List<TreeNode> ring = new ArrayList<>();
        ring.add(target);
        int edges = 0; // from the target to every node on this ring
        while (true) {
            int best = -1;
            for (TreeNode node : ring) {
                if (node.left == null && node.right == null && (best == -1 || node.val < best)) best = node.val;
            }
            if (best != -1) return best;
            List<TreeNode> outer = new ArrayList<>();
            for (TreeNode node : ring) {
                for (TreeNode near : new TreeNode[]{node.left, node.right, parent.get(node)}) {
                    if (near != null && seen.add(near)) outer.add(near);
                }
            }
            ring = outer;
            edges++;
        }
    }
}
