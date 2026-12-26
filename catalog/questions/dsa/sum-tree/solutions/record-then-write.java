class Solution {
    public List<Integer> sumTree(TreeNode root) {
        List<TreeNode> nodes = new ArrayList<>();
        Deque<TreeNode> todo = new ArrayDeque<>();
        if (root != null) todo.push(root);
        while (!todo.isEmpty()) {
            TreeNode node = todo.pop();
            nodes.add(node);
            if (node.left != null) todo.push(node.left);
            if (node.right != null) todo.push(node.right);
        }
        // Read only: every child still holds its original value.
        int[] totals = new int[nodes.size()];
        for (int i = 0; i < nodes.size(); i++) {
            TreeNode node = nodes.get(i);
            int left = node.left != null ? node.left.val : 0;
            int right = node.right != null ? node.right.val : 0;
            int total = left + right;
            totals[i] = total;
        }
        // Every total is noted, so the original values can go.
        for (int i = 0; i < nodes.size(); i++) {
            int newValue = totals[i];
            nodes.get(i).val = newValue;
        }
        List<Integer> result = new ArrayList<>();
        if (root != null) todo.push(root);
        while (!todo.isEmpty()) {
            TreeNode node = todo.pop();
            result.add(node.val);
            if (node.right != null) todo.push(node.right);
            if (node.left != null) todo.push(node.left);
        }
        return result;
    }
}
