class Solution {
    public int[] largestValues(TreeNode root) {
        List<Integer> result = new ArrayList<>();
        int depth = 0;
        while (true) {
            Integer best = null;
            // Each entry is a node and its depth, here.
            Deque<Object[]> stack = new ArrayDeque<>();
            if (root != null) stack.push(new Object[] {root, 0});
            while (!stack.isEmpty()) {
                Object[] top = stack.pop();
                TreeNode node = (TreeNode) top[0];
                int here = (Integer) top[1];
                if (here == depth && (best == null || node.val > best)) {
                    best = node.val;
                }
                for (TreeNode child : new TreeNode[] {node.left, node.right}) {
                    if (child != null) stack.push(new Object[] {child, here + 1});
                }
            }
            // No node is this deep, so the row above was the last one.
            if (best == null) break;
            result.add(best);
            depth++;
        }
        int[] out = new int[result.size()];
        for (int i = 0; i < out.length; i++) {
            out[i] = result.get(i);
        }
        return out;
    }
}
