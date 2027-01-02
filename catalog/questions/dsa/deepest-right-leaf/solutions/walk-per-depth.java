class Solution {
    public int deepestRightLeaf(TreeNode tree) {
        int best = -1;
        for (int depth = 0; ; depth++) {
            List<TreeNode> reached = new ArrayList<>();
            Deque<TreeNode> stack = new ArrayDeque<>();
            Deque<int[]> info = new ArrayDeque<>();
            stack.push(tree);
            info.push(new int[]{0, 0});
            while (!stack.isEmpty()) {
                TreeNode node = stack.pop();
                int[] here = info.pop();
                int d = here[0];
                boolean isRight = here[1] == 1;
                if (d == depth) {
                    reached.add(node);
                    // Every walk goes one level deeper, left to right, so a right leaf found now beats the one before it.
                    if (isRight && node.left == null && node.right == null) best = node.val;
                } else {
                    // The right child goes on first, so the left one comes off first.
                    if (node.right != null) {
                        stack.push(node.right);
                        info.push(new int[]{d + 1, 1});
                    }
                    if (node.left != null) {
                        stack.push(node.left);
                        info.push(new int[]{d + 1, 0});
                    }
                }
            }
            // No node is this deep, so every level has been searched.
            if (reached.isEmpty()) return best;
        }
    }
}
