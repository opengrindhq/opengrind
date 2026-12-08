class Solution {
    public List<List<Integer>> pathSum(TreeNode root, int targetSum) {
        List<List<Integer>> answers = new ArrayList<>();
        List<Integer> path = new ArrayList<>();
        int total = 0;
        // Each step is a node with a flag: true on the way in, false on the way out.
        Deque<TreeNode> nodes = new ArrayDeque<>();
        Deque<Boolean> entering = new ArrayDeque<>();
        if (root != null) {
            nodes.push(root);
            entering.push(true);
        }
        while (!nodes.isEmpty()) {
            TreeNode node = nodes.pop();
            boolean enter = entering.pop();
            if (!enter) {
                total -= node.val;
                path.remove(path.size() - 1);
                continue;
            }
            total += node.val;
            path.add(node.val);
            if (node.left == null && node.right == null && total == targetSum) {
                answers.add(new ArrayList<>(path));
            }
            nodes.push(node);
            entering.push(false);
            if (node.right != null) {
                nodes.push(node.right);
                entering.push(true);
            }
            if (node.left != null) {
                nodes.push(node.left);
                entering.push(true);
            }
        }
        return answers;
    }
}
