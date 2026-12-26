class Solution {
    public boolean evaluateTree(TreeNode root) {
        boolean answer;
        if (root.left == null) {
            // A leaf: its number is its answer.
            answer = root.val == 1;
        } else {
            boolean left = evaluateTree(root.left);
            boolean right = evaluateTree(root.right);
            if (root.val == 2) answer = left || right;
            else answer = left && right;
        }
        return answer;
    }
}
