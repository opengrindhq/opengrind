class Solution {
    // Every node built so far, in the order they were made.
    private final List<TreeNode> nodes = new ArrayList<>();

    private TreeNode find(int value) {
        for (int i = 0; i < nodes.size(); i++) {
            if (nodes.get(i).val == value) {
                return nodes.get(i);
            }
        }
        TreeNode node = new TreeNode(value, null, null);
        nodes.add(node);
        return node;
    }

    public TreeNode createBinaryTree(List<List<Integer>> descriptions) {
        nodes.clear();
        List<Integer> children = new ArrayList<>();
        for (List<Integer> d : descriptions) {
            int parent = d.get(0), child = d.get(1), isLeft = d.get(2);
            TreeNode p = find(parent);
            TreeNode c = find(child);
            if (isLeft == 1) {
                p.left = c;
            } else {
                p.right = c;
            }
            children.add(child);
        }
        // The root is the one value that never appears as a child.
        for (TreeNode node : nodes) {
            if (!children.contains(node.val)) {
                return node;
            }
        }
        return null;
    }
}
