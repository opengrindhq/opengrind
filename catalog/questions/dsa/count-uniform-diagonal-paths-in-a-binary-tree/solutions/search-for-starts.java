class Solution {
    public int countUniformDiagonals(TreeNode root) {
        List<TreeNode> nodes = new ArrayList<>();
        if (root != null) nodes.add(root);
        for (int i = 0; i < nodes.size(); i++) {
            TreeNode node = nodes.get(i);
            if (node.left != null) nodes.add(node.left);
            if (node.right != null) nodes.add(node.right);
        }
        int count = 0;
        for (int i = 0; i < nodes.size(); i++) {
            TreeNode start = nodes.get(i);
            // Look through the list for a node whose right child is this one.
            TreeNode parent = null;
            for (int j = 0; j < nodes.size() && parent == null; j++) {
                if (nodes.get(j).right == start) parent = nodes.get(j);
            }
            if (parent != null) continue;
            boolean uniform = true;
            int length = 0;
            for (TreeNode node = start; node != null; node = node.right) {
                length++;
                if (node.val != start.val) uniform = false;
            }
            if (uniform && length >= 2) count++;
        }
        return count;
    }
}
