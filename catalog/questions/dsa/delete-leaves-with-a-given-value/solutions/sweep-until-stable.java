class Solution {
    // A node still to look at, with the parent it hangs from and the side it hangs on.
    private record Item(TreeNode parent, String side, TreeNode node) {}

    public TreeNode removeLeafNodes(TreeNode root, int target) {
        // Sweep the whole tree, cutting every target leaf, and repeat until a sweep cuts nothing.
        while (true) {
            List<TreeNode> cut = new ArrayList<>(); // the nodes this sweep cuts
            int looked = 0; // how many nodes this sweep looks at
            Deque<Item> stack = new ArrayDeque<>();
            stack.push(new Item(null, null, root));
            while (!stack.isEmpty()) {
                Item item = stack.pop();
                TreeNode parent = item.parent(), node = item.node();
                String side = item.side();
                if (node == null) continue;
                looked++;
                if (node.left == null && node.right == null && node.val == target) {
                    cut.add(node);
                    if (parent == null) return null;
                    if (side.equals("left")) parent.left = null;
                    else parent.right = null;
                    continue;
                }
                stack.push(new Item(node, "left", node.left));
                stack.push(new Item(node, "right", node.right));
            }
            if (cut.isEmpty()) return root;
        }
    }
}
