import java.util.ArrayDeque;
import java.util.ArrayList;
import java.util.Deque;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

class Solution {
    public int maxPathSum(TreeNode root) {
        List<TreeNode> order = new ArrayList<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            order.add(node);
            if (node.left != null) stack.push(node.left);
            if (node.right != null) stack.push(node.right);
        }
        // gain.get(node): the best path that starts at node and goes down one side, or stops at node.
        Map<TreeNode, Integer> gain = new HashMap<>();
        int best = root.val;
        for (int i = order.size() - 1; i >= 0; i--) {
            TreeNode node = order.get(i);
            int left = node.left != null ? Math.max(gain.get(node.left), 0) : 0;
            int right = node.right != null ? Math.max(gain.get(node.right), 0) : 0;
            // bend: the best path whose highest node is this one, down both sides.
            int bend = node.val + left + right;
            best = Math.max(best, bend);
            // up: what this node hands its parent, one side only.
            int up = node.val + Math.max(left, right);
            gain.put(node, up);
        }
        return best;
    }
}
