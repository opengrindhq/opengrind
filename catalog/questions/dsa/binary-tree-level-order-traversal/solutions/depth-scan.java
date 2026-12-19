class Solution {
    public List<List<Integer>> levelOrder(TreeNode root) {
        List<List<Integer>> result = new ArrayList<>();
        int depth = 0;
        while (true) {
            List<Integer> values = new ArrayList<>();
            // Each entry is a node and its depth, here.
            Deque<Object[]> stack = new ArrayDeque<>();
            if (root != null) {
                stack.push(new Object[] {root, 0});
            }
            while (!stack.isEmpty()) {
                Object[] top = stack.pop();
                TreeNode node = (TreeNode) top[0];
                int here = (Integer) top[1];
                if (here == depth) {
                    values.add(node.val);
                }
                // The right child goes on first so the left child is popped first: same-depth values come out left to right.
                for (TreeNode child : new TreeNode[] {node.right, node.left}) {
                    if (child != null) {
                        stack.push(new Object[] {child, here + 1});
                    }
                }
            }
            if (values.isEmpty()) {
                return result;
            }
            result.add(values);
            depth++;
        }
    }
}
