class Solution {
    private TreeNode findParent(TreeNode root, int child) {
        // Search the whole tree for the node whose child is `child`.
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            if (node.left != null && node.left.val == child) return node;
            if (node.right != null && node.right.val == child) return node;
            if (node.left != null) stack.push(node.left);
            if (node.right != null) stack.push(node.right);
        }
        throw new IllegalArgumentException("value not in tree");
    }

    private String pathFromRoot(TreeNode root, int value) {
        StringBuilder letters = new StringBuilder();
        while (value != root.val) {
            TreeNode found = findParent(root, value);
            boolean onLeft = found.left != null && found.left.val == value;
            letters.append(onLeft ? 'L' : 'R');
            value = found.val;
        }
        return letters.reverse().toString();
    }

    public String getDirections(TreeNode root, int startValue, int destValue) {
        String up = pathFromRoot(root, startValue);
        String down = pathFromRoot(root, destValue);
        // The moves both paths begin with: down to the last node they share.
        int common = 0;
        while (common < Math.min(up.length(), down.length()) && up.charAt(common) == down.charAt(common)) {
            common++;
        }
        String walk = "U".repeat(up.length() - common) + down.substring(common);
        return walk;
    }
}
