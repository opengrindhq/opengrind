class Solution {
    public int sumEvenGrandparent(TreeNode root) {
        int total = 0;
        Deque<TreeNode> nodes = new ArrayDeque<>();
        Deque<int[]> above = new ArrayDeque<>();
        if (root != null) {
            nodes.push(root);
            above.push(new int[]{1, 1});
        }
        while (!nodes.isEmpty()) {
            TreeNode node = nodes.pop();
            int[] up = above.pop();
            if (up[1] % 2 == 0) {
                total += node.val;
            }
            for (TreeNode child : new TreeNode[]{node.left, node.right}) {
                if (child != null) {
                    nodes.push(child);
                    above.push(new int[]{node.val, up[0]});
                }
            }
        }
        return total;
    }
}
