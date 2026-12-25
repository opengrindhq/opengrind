class Solution {
    public String smallestFromLeaf(TreeNode root) {
        List<String> words = new ArrayList<>();
        // Two stacks that move together: a node, and the path above it.
        Deque<TreeNode> nodes = new ArrayDeque<>();
        Deque<String> paths = new ArrayDeque<>();
        nodes.push(root);
        paths.push("");
        while (!nodes.isEmpty()) {
            TreeNode node = nodes.pop();
            String above = paths.pop();
            String path = above + (char) ('a' + node.val);
            if (node.left == null && node.right == null) {
                words.add(new StringBuilder(path).reverse().toString());
            }
            if (node.left != null) {
                nodes.push(node.left);
                paths.push(path);
            }
            if (node.right != null) {
                nodes.push(node.right);
                paths.push(path);
            }
        }
        return Collections.min(words);
    }
}
