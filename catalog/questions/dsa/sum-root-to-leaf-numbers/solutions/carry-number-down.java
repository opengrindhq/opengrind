import java.util.ArrayDeque;
import java.util.Deque;

class Solution {
    public int sumNumbers(TreeNode root) {
        int total = 0;
        Deque<TreeNode> nodes = new ArrayDeque<>();
        Deque<Integer> numbers = new ArrayDeque<>();
        nodes.push(root);
        numbers.push(root.val);
        while (!nodes.isEmpty()) {
            TreeNode node = nodes.pop();
            int number = numbers.pop();
            if (node.left == null && node.right == null) {
                total += number;
                continue;
            }
            if (node.right != null) {
                nodes.push(node.right);
                numbers.push(number * 10 + node.right.val);
            }
            if (node.left != null) {
                nodes.push(node.left);
                numbers.push(number * 10 + node.left.val);
            }
        }
        return total;
    }
}
