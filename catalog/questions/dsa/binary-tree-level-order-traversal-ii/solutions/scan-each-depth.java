class Solution {
    private record Entry(TreeNode node, int here) {}

    public List<List<Integer>> levelOrderBottom(TreeNode root) {
        List<List<Integer>> groups = new ArrayList<>();
        if (root == null) {
            return groups;
        }
        int depth = 0;
        while (true) {
            // One walk from the root, which keeps only the values at this depth.
            List<Integer> values = new ArrayList<>();
            Deque<Entry> stack = new ArrayDeque<>();
            stack.push(new Entry(root, 0));
            while (!stack.isEmpty()) {
                Entry entry = stack.pop();
                TreeNode node = entry.node();
                int here = entry.here();
                if (here == depth) {
                    values.add(node.val);
                } else {
                    // Push right first so the left child is popped first and the group stays left to right.
                    if (node.right != null) {
                        stack.push(new Entry(node.right, here + 1));
                    }
                    if (node.left != null) {
                        stack.push(new Entry(node.left, here + 1));
                    }
                }
            }
            if (values.isEmpty()) {
                break;
            }
            groups.add(values);
            depth++;
        }
        Collections.reverse(groups);
        return groups;
    }
}
