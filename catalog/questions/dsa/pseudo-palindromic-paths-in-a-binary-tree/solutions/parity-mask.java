class Solution {
    public int pseudoPalindromicPaths(TreeNode root) {
        int count = 0;
        // Each node waits with the mask handed down to it: bit d is 1 when digit d has an odd count above the node.
        Deque<TreeNode> stack = new ArrayDeque<>();
        Deque<Integer> masks = new ArrayDeque<>();
        stack.push(root);
        masks.push(0);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            int above = masks.pop();
            int digit = node.val;
            int odd = above ^ (1 << digit);  // flip this digit's bit
            if (node.left == null && node.right == null) {
                int lower = odd - 1;
                int rest = odd & lower;  // the lowest 1 is gone, so nothing is left if it was the only one
                if (rest == 0) count++;
            } else {
                if (node.left != null) {
                    stack.push(node.left);
                    masks.push(odd);
                }
                if (node.right != null) {
                    stack.push(node.right);
                    masks.push(odd);
                }
            }
        }
        return count;
    }
}
