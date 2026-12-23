import java.util.ArrayDeque;
import java.util.Deque;

class Solution {
    public int closestValue(TreeNode root, int target) {
        TreeNode best = root;
        Deque<TreeNode> waiting = new ArrayDeque<>();
        waiting.push(root);
        while (!waiting.isEmpty()) {
            TreeNode node = waiting.pop();
            long gap = Math.abs((long) node.val - target);
            long bestGap = Math.abs((long) best.val - target);
            if (gap < bestGap || (gap == bestGap && node.val < best.val)) {
                best = node;
            }
            if (node.right != null) waiting.push(node.right);
            if (node.left != null) waiting.push(node.left);
        }
        return best.val;
    }
}
