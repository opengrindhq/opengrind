class Solution {
    public boolean isEvenOddTree(TreeNode root) {
        Deque<TreeNode> row = new ArrayDeque<>();
        row.add(root);
        int level = 0;
        while (!row.isEmpty()) {
            boolean hasPrev = false;
            int prev = 0;
            int width = row.size();
            Deque<TreeNode> below = new ArrayDeque<>();
            for (int i = 0; i < width; i++) {
                TreeNode node = row.poll();
                int v = node.val;
                if (level % 2 == 0) {
                    if (v % 2 == 0 || (hasPrev && v <= prev)) return false;
                } else {
                    if (v % 2 != 0 || (hasPrev && v >= prev)) return false;
                }
                hasPrev = true;
                prev = v;
                if (node.left != null) below.add(node.left);
                if (node.right != null) below.add(node.right);
            }
            row = below;
            level++;
        }
        return true;
    }
}
