class Solution {
    public int kthLargestPerfectSubtree(TreeNode root, int k) {
        // Breadth-first order puts every parent before its children, so reading it backwards handles children first.
        List<TreeNode> order = new ArrayList<>();
        order.add(root);
        for (int i = 0; i < order.size(); i++) {
            TreeNode node = order.get(i);
            if (node.left != null) order.add(node.left);
            if (node.right != null) order.add(node.right);
        }
        Map<TreeNode, Integer> height = new IdentityHashMap<>();  // height if the subtree is perfect, else -1
        List<Integer> sizes = new ArrayList<>();
        for (int i = order.size() - 1; i >= 0; i--) {
            TreeNode node = order.get(i);
            int h = -1;
            if (node.left == null && node.right == null) {
                h = 0;
            } else if (node.left != null && node.right != null) {
                int leftHeight = height.get(node.left);
                int rightHeight = height.get(node.right);
                if (leftHeight >= 0 && leftHeight == rightHeight) h = leftHeight + 1;
            }
            height.put(node, h);
            if (h >= 0) sizes.add((1 << (h + 1)) - 1);
        }
        sizes.sort(Collections.reverseOrder());
        return k <= sizes.size() ? sizes.get(k - 1) : -1;
    }
}
