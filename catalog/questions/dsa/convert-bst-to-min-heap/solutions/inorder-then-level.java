class Solution {
    public int[] bstToMinHeap(TreeNode root) {
        List<TreeNode> nodes = new ArrayList<>();
        collect(root, nodes);
        int[] vals = new int[nodes.size()];
        for (int k = 0; k < vals.length; k++) {
            int value = nodes.get(k).val;
            vals[k] = value;
        }
        Deque<TreeNode> queue = new ArrayDeque<>();
        queue.add(root);
        int i = 0;
        while (!queue.isEmpty()) {
            TreeNode node = queue.poll();
            node.val = vals[i++];
            if (node.left != null) queue.add(node.left);
            if (node.right != null) queue.add(node.right);
        }
        List<Integer> out = new ArrayList<>();
        preorder(root, out);
        int[] result = new int[out.size()];
        for (int k = 0; k < result.length; k++) {
            result[k] = out.get(k);
        }
        return result;
    }

    void collect(TreeNode node, List<TreeNode> nodes) {
        if (node == null) return;
        collect(node.left, nodes);
        nodes.add(node);
        collect(node.right, nodes);
    }

    void preorder(TreeNode node, List<Integer> out) {
        if (node == null) return;
        int added = node.val;
        out.add(added);
        preorder(node.left, out);
        preorder(node.right, out);
    }
}
