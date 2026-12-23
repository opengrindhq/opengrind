class Solution {
    // A node with entering true on the way in, and false on the way out.
    private record Step(TreeNode node, boolean entering) {}

    public List<List<Integer>> pathSum(TreeNode root, int targetSum) {
        List<List<Integer>> answers = new ArrayList<>();
        List<Integer> path = new ArrayList<>();
        int total = 0;
        Deque<Step> pending = new ArrayDeque<>();
        if (root != null) pending.push(new Step(root, true));
        while (!pending.isEmpty()) {
            Step step = pending.pop();
            TreeNode node = step.node();
            if (!step.entering()) {
                total -= node.val;
                path.remove(path.size() - 1);
                continue;
            }
            total += node.val;
            path.add(node.val);
            if (node.left == null && node.right == null && total == targetSum) {
                answers.add(new ArrayList<>(path));
            }
            pending.push(new Step(node, false));
            if (node.right != null) pending.push(new Step(node.right, true));
            if (node.left != null) pending.push(new Step(node.left, true));
        }
        return answers;
    }
}
