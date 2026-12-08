class Solution {
    public TreeNode createBinaryTree(List<List<Integer>> descriptions) {
        Map<Integer, TreeNode> nodes = new HashMap<>();
        Set<Integer> hasParent = new HashSet<>();
        for (List<Integer> d : descriptions) {
            int parent = d.get(0), child = d.get(1), isLeft = d.get(2);
            TreeNode p = nodes.computeIfAbsent(parent, v -> new TreeNode(v, null, null));
            TreeNode c = nodes.computeIfAbsent(child, v -> new TreeNode(v, null, null));
            if (isLeft == 1) {
                p.left = c;
            } else {
                p.right = c;
            }
            hasParent.add(child);
        }
        // The root is the one value that never appears as a child.
        for (Map.Entry<Integer, TreeNode> entry : nodes.entrySet()) {
            if (!hasParent.contains(entry.getKey())) {
                return entry.getValue();
            }
        }
        return null;
    }
}
