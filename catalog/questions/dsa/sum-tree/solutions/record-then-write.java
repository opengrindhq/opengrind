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
        int[] totals = new int[nodes.size()];
        for (int i = 0; i < nodes.size(); i++) {
            TreeNode node = nodes.get(i);
            int total = 0;
            if (node.left != null) total += node.left.val;
            if (node.right != null) total += node.right.val;
            totals[i] = total;
        }
        for (int i = 0; i < nodes.size(); i++) nodes.get(i).val = totals[i];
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
