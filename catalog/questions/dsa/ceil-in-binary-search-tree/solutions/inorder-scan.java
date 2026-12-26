class Solution {
    public int ceilInBst(TreeNode root, int key) {
        List<Integer> values = new ArrayList<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        TreeNode node = root;
        while (!stack.isEmpty() || node != null) {
            while (node != null) {
                stack.push(node);
                node = node.left;
            }
            node = stack.pop();
            values.add(node.val);
            node = node.right;
        }
        int best = -1;
        for (int v : values) {
            if (v >= key && (best == -1 || v < best)) {
                best = v;
            }
        }
        return best;
    }
}
