class Solution {
    public int countUniformDiagonals(TreeNode root) {
        int count = 0;
        Deque<TreeNode> starts = new ArrayDeque<>();
        if (root != null) starts.push(root);
        while (!starts.isEmpty()) {
            TreeNode start = starts.pop();
            boolean uniform = true;
            int length = 0;
            for (TreeNode node = start; node != null; node = node.right) {
                length++;
                if (node.val != start.val) uniform = false;
                if (node.left != null) starts.push(node.left);
            }
            if (uniform && length >= 2) count++;
        }
        return count;
    }
}
