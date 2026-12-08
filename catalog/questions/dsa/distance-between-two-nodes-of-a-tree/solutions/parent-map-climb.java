class Solution {
    public int distanceBetweenNodes(TreeNode root, int a, int b) {
        Map<TreeNode, TreeNode> parent = new HashMap<>();
        List<TreeNode> pending = new ArrayList<>();
        parent.put(root, null);
        pending.add(root);
        TreeNode nodeA = null;
        TreeNode nodeB = null;
        for (int i = 0; i < pending.size(); i++) {
            TreeNode node = pending.get(i);
            if (node.val == a) nodeA = node;
            if (node.val == b) nodeB = node;
            for (TreeNode child : new TreeNode[] {node.left, node.right}) {
                if (child != null) {
                    parent.put(child, node);
                    pending.add(child);
                }
            }
        }
        // Every node on the way up from a, with its number of steps from a.
        Map<TreeNode, Integer> stepsFromA = new HashMap<>();
        int steps = 0;
        for (TreeNode node = nodeA; node != null; node = parent.get(node)) {
            stepsFromA.put(node, steps++);
        }
        // Climb from b until the walk meets a node already on a's way up.
        TreeNode node = nodeB;
        steps = 0;
        while (!stepsFromA.containsKey(node)) {
            node = parent.get(node);
            steps++;
        }
        return steps + stepsFromA.get(node);
    }
}
