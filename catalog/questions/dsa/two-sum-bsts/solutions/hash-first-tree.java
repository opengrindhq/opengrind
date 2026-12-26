class Solution {
    public boolean twoSumBsts(TreeNode root1, TreeNode root2, int target) {
        // Remember every value of the first tree, then look up each partner from the second tree.
        Set<Integer> first = new HashSet<>();
        Deque<TreeNode> pending = new ArrayDeque<>();
        pending.push(root1);
        while (!pending.isEmpty()) {
            TreeNode node = pending.pop();
            first.add(node.val);
            if (node.left != null) pending.push(node.left);
            if (node.right != null) pending.push(node.right);
        }
        pending.push(root2);
        while (!pending.isEmpty()) {
            TreeNode node = pending.pop();
            int need = target - node.val;
            if (first.contains(need)) return true;
            if (node.left != null) pending.push(node.left);
            if (node.right != null) pending.push(node.right);
        }
        return false;
    }
}
