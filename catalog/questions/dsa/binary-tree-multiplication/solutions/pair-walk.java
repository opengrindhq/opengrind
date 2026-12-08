class Solution {
    public int mirrorProductSum(TreeNode root) {
        final long MOD = 1000000007L;
        if (root == null) return 0;
        long total = (long) root.val * root.val % MOD;
        Deque<TreeNode[]> pairs = new ArrayDeque<>();
        if (root.left != null && root.right != null) pairs.push(new TreeNode[]{root.left, root.right});
        while (!pairs.isEmpty()) {
            TreeNode[] cur = pairs.pop();
            TreeNode a = cur[0], b = cur[1];
            total = (total + 2L * a.val * b.val) % MOD;
            if (a.left != null && b.right != null) pairs.push(new TreeNode[]{a.left, b.right});
            if (a.right != null && b.left != null) pairs.push(new TreeNode[]{a.right, b.left});
        }
        return (int) total;
    }
}
