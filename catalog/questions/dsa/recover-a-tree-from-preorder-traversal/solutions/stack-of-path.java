class Solution {
    public TreeNode recoverFromPreorder(String traversal) {
        TreeNode root = null;
        // path.get(d) is the latest node written at depth d.
        List<TreeNode> path = new ArrayList<>();
        int i = 0;
        while (i < traversal.length()) {
            int depth = 0;
            while (traversal.charAt(i) == '-') {
                depth++;
                i++;
            }
            int value = 0;
            while (i < traversal.length() && Character.isDigit(traversal.charAt(i))) {
                value = value * 10 + (traversal.charAt(i) - '0');
                i++;
            }
            TreeNode node = new TreeNode(value);
            // Cut the path back to this node's depth: its parent is then on top.
            while (path.size() > depth) {
                path.remove(path.size() - 1);
            }
            if (path.isEmpty()) {
                root = node;
            } else {
                TreeNode parent = path.get(path.size() - 1);
                if (parent.left == null) {
                    parent.left = node;
                } else {
                    parent.right = node;
                }
            }
            path.add(node);
        }
        return root;
    }
}
