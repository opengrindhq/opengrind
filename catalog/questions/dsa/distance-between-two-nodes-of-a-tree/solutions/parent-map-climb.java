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
        // Climb from a to the root. Mark every node with its number of steps from a.
        Map<TreeNode, Integer> stepsFromA = new HashMap<>();
        int stepsA = 0;
        for (TreeNode climbA = nodeA; climbA != null; climbA = parent.get(climbA)) {
            stepsFromA.put(climbA, stepsA++);
        }
        // Climb from b to the first marked node: the meeting point.
        TreeNode climbB = nodeB;
        int stepsB = 0;
        while (!stepsFromA.containsKey(climbB)) {
            stepsB++;
            climbB = parent.get(climbB);
        }
        return stepsFromA.get(climbB) + stepsB;
    }
}
