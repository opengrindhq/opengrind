import java.util.ArrayDeque;
import java.util.Deque;

class Solution {
    public int sumNumbers(TreeNode root) {
        int total = 0;
        Deque<TreeNode> nodes = new ArrayDeque<>();
        Deque<String> texts = new ArrayDeque<>();
        nodes.push(root);
        texts.push(String.valueOf(root.val));
        while (!nodes.isEmpty()) {
            TreeNode node = nodes.pop();
            String digits = texts.pop();
            if (node.left == null && node.right == null) {
                total += Integer.parseInt(digits);
                continue;
            }
            if (node.right != null) {
                nodes.push(node.right);
                texts.push(digits + node.right.val);
            }
            if (node.left != null) {
                nodes.push(node.left);
                texts.push(digits + node.left.val);
            }
        }
        return total;
    }
}
