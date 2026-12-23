class Solution {
    public List<Integer> postorderTraversal(TreeNode root) {
        List<Integer> mirrored = new ArrayList<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        if (root != null) stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            mirrored.add(node.val);
            if (node.left != null) stack.push(node.left);
            if (node.right != null) stack.push(node.right);
        }
        List<Integer> result = new ArrayList<>(mirrored);
        Collections.reverse(result);
        return result;
    }
}
