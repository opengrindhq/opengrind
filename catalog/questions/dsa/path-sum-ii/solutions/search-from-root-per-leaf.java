class Solution {
    // A node still to look at, with the values on the way down to it.
    private record Entry(TreeNode node, List<Integer> path) {}

    public List<List<Integer>> pathSum(TreeNode root, int targetSum) {
        List<List<Integer>> answers = new ArrayList<>();
        if (root == null) return answers;
        List<TreeNode> leaves = new ArrayList<>();
        Deque<TreeNode> pending = new ArrayDeque<>();
        pending.push(root);
        while (!pending.isEmpty()) {
            TreeNode node = pending.pop();
            if (node.left == null && node.right == null) leaves.add(node);
            if (node.left != null) pending.push(node.left);
            if (node.right != null) pending.push(node.right);
        }
        for (TreeNode leaf : leaves) {
            List<Integer> path = findPath(root, leaf);
            int total = 0;
            for (int value : path) total += value;
            if (total == targetSum) answers.add(path);
        }
        return answers;
    }

    // Search from the root until the target node is reached, and return the values on the way.
    private List<Integer> findPath(TreeNode root, TreeNode target) {
        Deque<Entry> pending = new ArrayDeque<>();
        pending.push(new Entry(root, List.of(root.val)));
        while (!pending.isEmpty()) {
            Entry entry = pending.pop();
            TreeNode node = entry.node();
            List<Integer> path = entry.path();
            if (node == target) return path;
            if (node.right != null) pending.push(new Entry(node.right, extend(path, node.right.val)));
            if (node.left != null) pending.push(new Entry(node.left, extend(path, node.left.val)));
        }
        return List.of();
    }

    private List<Integer> extend(List<Integer> path, int value) {
        List<Integer> longer = new ArrayList<>(path);
        longer.add(value);
        return longer;
    }
}
