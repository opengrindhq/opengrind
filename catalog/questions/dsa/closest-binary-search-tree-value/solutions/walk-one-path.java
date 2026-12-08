class Solution {
    public int closestValue(TreeNode root, int target) {
        int best = root.val;
        TreeNode node = root;
        while (node != null) {
            long newGap = Math.abs((long) node.val - target);
            long bestGap = Math.abs((long) best - target);
            if (newGap < bestGap || (newGap == bestGap && node.val < best)) {
                best = node.val;
            }
            node = target < node.val ? node.left : node.right;
        }
        return best;
    }
}
