class Solution {
    public int longestUnivaluePath(TreeNode root) {
        if (root == null) {
            return 0;
        }
        Map<TreeNode, TreeNode> parent = new HashMap<>();
        parent.put(root, null);
        List<TreeNode> nodes = new ArrayList<>();
        nodes.add(root);
        for (int i = 0; i < nodes.size(); i++) {
            TreeNode node = nodes.get(i);
            for (TreeNode child : new TreeNode[]{node.left, node.right}) {
                if (child != null) {
                    parent.put(child, node);
                    nodes.add(child);
                }
            }
        }
        int best = 0;
        for (TreeNode a : nodes) {
            // Walk up from a, recording how many steps each ancestor is away.
            Map<TreeNode, Integer> up = new HashMap<>();
            TreeNode x = a;
            for (int steps = 0; x != null; steps++) {
                up.put(x, steps);
                x = parent.get(x);
            }
            // row: the edges from a to every node b, or 0 when no equal-value path joins them.
            int[] row = new int[nodes.size()];
            for (int j = 0; j < nodes.size(); j++) {
                TreeNode b = nodes.get(j);
                if (a == b || a.val != b.val) {
                    continue;
                }
                // Walk up from b until it reaches an ancestor of a: the meeting point.
                TreeNode top = b;
                int downSteps = 0;
                while (!up.containsKey(top)) {
                    top = parent.get(top);
                    downSteps++;
                }
                // Every node on both sides, meeting point included, must hold the same value.
                x = a;
                while (x != top && x.val == a.val) {
                    x = parent.get(x);
                }
                TreeNode y = b;
                while (y != top && y.val == a.val) {
                    y = parent.get(y);
                }
                if (x == top && y == top && top.val == a.val) {
                    row[j] = up.get(top) + downSteps;
                    best = Math.max(best, row[j]);
                }
            }
        }
        return best;
    }
}
