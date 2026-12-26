class Solution {
    public int sumEvenGrandparent(TreeNode root) {
        int total = 0;
        // The two stacks move together: above holds each node's parent value and grandparent value.
        // Nothing is above the root, so both start at 1: odd, so it never counts.
        Deque<TreeNode> nodes = new ArrayDeque<>();
        Deque<int[]> above = new ArrayDeque<>();
        nodes.push(root);
        above.push(new int[]{1, 1});
        while (!nodes.isEmpty()) {
            TreeNode node = nodes.pop();
            int[] up = above.pop();
            int parent = up[0];
            int grand = up[1];
            if (grand % 2 == 0) {
                total += node.val;
            }
            for (TreeNode child : new TreeNode[]{node.left, node.right}) {
                if (child != null) {
                    // One level down, this node is the parent and its parent is the grandparent.
                    nodes.push(child);
                    above.push(new int[]{node.val, parent});
                }
            }
        }
        return total;
    }
}
