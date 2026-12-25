class Solution {
    public boolean isEvenOddTree(TreeNode root) {
        Deque<TreeNode> below = new ArrayDeque<>();
        below.add(root);
        int level = -1;
        while (!below.isEmpty()) {
            Deque<TreeNode> row = below;
            below = new ArrayDeque<>();
            level++;
            boolean wantsOdd = level % 2 == 0;  // level 0 holds odd values, level 1 even ones, and so on
            boolean hasPrev = false;  // a new level starts with nothing to compare against
            int prev = 0;
            int width = row.size();
            for (int i = 0; i < width; i++) {
                TreeNode node = row.poll();
                int value = node.val;
                if (wantsOdd) {
                    if (value % 2 == 0 || (hasPrev && value <= prev)) return false;
                } else {
                    if (value % 2 != 0 || (hasPrev && value >= prev)) return false;
                }
                hasPrev = true;
                prev = value;
                if (node.left != null) below.add(node.left);
                if (node.right != null) below.add(node.right);
            }
        }
        return true;
    }
}
