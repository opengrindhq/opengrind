class Solution {
    public boolean isCousins(TreeNode root, int x, int y) {
        // Value -> {depth, parent's value}. The root's parent is -1, which no node holds.
        Map<Integer, int[]> found = new HashMap<>();
        walk(root, -1, 0, x, y, found);
        int depthX = found.get(x)[0], parentX = found.get(x)[1];
        int depthY = found.get(y)[0], parentY = found.get(y)[1];
        return depthX == depthY && parentX != parentY;
    }

    private void walk(TreeNode node, int parent, int depth, int x, int y, Map<Integer, int[]> found) {
        if (node == null) {
            return;
        }
        if (node.val == x || node.val == y) {
            found.put(node.val, new int[]{depth, parent});
        }
        int childDepth = depth + 1;
        walk(node.left, node.val, childDepth, x, y, found);
        walk(node.right, node.val, childDepth, x, y, found);
    }
}
