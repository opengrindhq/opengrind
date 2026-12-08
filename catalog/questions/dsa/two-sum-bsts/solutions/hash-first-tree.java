class Solution {
    public boolean twoSumBsts(TreeNode root1, TreeNode root2, int target) {
        // Remember every value of the first tree, then look up each partner from the second tree.
        Set<Integer> first = new HashSet<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root1);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            first.add(node.val);
            if (node.left != null) stack.push(node.left);
            if (node.right != null) stack.push(node.right);
        }
        stack.push(root2);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            if (first.contains(target - node.val)) return true;
            if (node.left != null) stack.push(node.left);
            if (node.right != null) stack.push(node.right);
        }
        return false;
    }
}
