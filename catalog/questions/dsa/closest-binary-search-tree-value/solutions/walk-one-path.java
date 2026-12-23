class Solution {
    public int closestValue(TreeNode root, int target) {
        TreeNode best = root;
        TreeNode node = root;
        while (node != null) {
            long gap = Math.abs((long) node.val - target);
            long bestGap = Math.abs((long) best.val - target);
            if (gap < bestGap || (gap == bestGap && node.val < best.val)) {
                best = node;
            }
            // The side not taken holds only values farther from the target than this node.
            node = target < node.val ? node.left : node.right;
        }
        return best.val;
    }
}
