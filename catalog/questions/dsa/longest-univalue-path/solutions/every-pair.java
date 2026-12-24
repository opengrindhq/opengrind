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
            // row: the edges from a to every node b, or 0 when no equal-value path joins them.
            List<Integer> row = new ArrayList<>();
            for (TreeNode b : nodes) {
                int edges = 0;
                if (a != b && a.val == b.val) {
                    // Walk up from a, recording how many steps each ancestor is away.
                    Map<TreeNode, Integer> up = new HashMap<>();
                    int steps = 0;
                    for (TreeNode x = a; x != null; x = parent.get(x)) {
                        up.put(x, steps);
                        steps++;
                    }
                    // Walk up from b until it reaches an ancestor of a: the meeting point.
                    TreeNode top = b;
                    int downSteps = 0;
                    while (!up.containsKey(top)) {
                        top = parent.get(top);
                        downSteps++;
                    }
                    // Every node on both sides, meeting point included, must hold the same value.
                    boolean ok = top.val == a.val;
                    for (TreeNode start : new TreeNode[]{a, b}) {
                        for (TreeNode x = start; x != top; x = parent.get(x)) {
                            if (x.val != a.val) {
                                ok = false;
                            }
                        }
                    }
                    if (ok) {
                        edges = up.get(top) + downSteps;
                    }
                }
                row.add(edges);
                best = Math.max(best, edges);
            }
        }
        return best;
    }
}
