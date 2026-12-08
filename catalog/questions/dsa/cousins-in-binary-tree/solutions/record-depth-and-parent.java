class Solution {
    public boolean isCousins(TreeNode root, int x, int y) {
        // Value -> {depth, parent's value}. The root's parent is -1, which no node holds.
        Map<Integer, int[]> found = new HashMap<>();
        walk(root, -1, 0, x, y, found);
        int[] a = found.get(x);
        int[] b = found.get(y);
        return a[0] == b[0] && a[1] != b[1];
    }

    private void walk(TreeNode node, int parent, int depth, int x, int y, Map<Integer, int[]> found) {
        if (node == null) {
            return;
        }
        if (node.val == x || node.val == y) {
            found.put(node.val, new int[]{depth, parent});
        }
        walk(node.left, node.val, depth + 1, x, y, found);
        walk(node.right, node.val, depth + 1, x, y, found);
    }
}
