import java.util.*;

class Solution {
    public List<Integer> closestKValues(TreeNode root, int target, int k) {
        // How far each value is from the target.
        Map<Integer, Integer> gaps = new HashMap<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            int gap = Math.abs(node.val - target);
            gaps.put(node.val, gap);
            if (node.left != null) stack.push(node.left);
            if (node.right != null) stack.push(node.right);
        }
        // Nearest value first.
        List<Integer> ordered = new ArrayList<>(gaps.keySet());
        ordered.sort(Comparator.comparing(gaps::get));
        return new ArrayList<>(ordered.subList(0, k));
    }
}
