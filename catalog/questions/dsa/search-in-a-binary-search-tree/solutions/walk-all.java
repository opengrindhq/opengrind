import java.util.Deque;
import java.util.LinkedList;

class Solution {
    public TreeNode searchBST(TreeNode root, int val) {
        Deque<TreeNode> stack = new LinkedList<>();  // unlike ArrayDeque, it can hold null
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            if (node == null) continue;
            int value = node.val;
            if (value == val) return node;
            stack.push(node.left);
            stack.push(node.right);
        }
        return null;
    }
}
