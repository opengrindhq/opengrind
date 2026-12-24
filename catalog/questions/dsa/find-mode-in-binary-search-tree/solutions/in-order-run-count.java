class Solution {
    public List<Integer> findMode(TreeNode root) {
        List<Integer> modes = new ArrayList<>();
        int best = 0;
        int count = 0;
        int prev = 0;
        boolean started = false;
        Deque<TreeNode> pending = new ArrayDeque<>();
        TreeNode node = root;
        while (!pending.isEmpty() || node != null) {
            while (node != null) {
                pending.push(node);
                node = node.left;
            }
            TreeNode current = pending.pop();
            int value = current.val;
            if (started && value == prev) {
                count++;
            } else {
                prev = value;
                count = 1;
                started = true;
            }
            if (count > best) {
                best = count;
                modes.clear();
                modes.add(value);
            } else if (count == best) {
                modes.add(value);
            }
            node = current.right;
        }
        return modes;
    }
}
