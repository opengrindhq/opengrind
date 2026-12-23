import java.util.*;

class Solution {
    public List<Integer> closestKValues(TreeNode root, int target, int k) {
        // An iterative in-order walk gives the values in sorted order.
        List<Integer> values = new ArrayList<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        TreeNode node = root;
        while (!stack.isEmpty() || node != null) {
            while (node != null) {
                stack.push(node);
                node = node.left;
            }
            TreeNode current = stack.pop();
            values.add(current.val);
            node = current.right;
        }

        // The k nearest values are one run of k neighbours in the sorted list. Find where that run starts.
        int lo = 0, hi = values.size() - k;
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            // Move the run one place right: one value leaves, one joins. Which is nearer?
            int leaves = values.get(mid), joins = values.get(mid + k);
            int before = Math.abs(target - leaves);
            int after = Math.abs(joins - target);
            if (before > after) lo = mid + 1;
            else hi = mid;
        }
        return new ArrayList<>(values.subList(lo, lo + k));
    }
}
