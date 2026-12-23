import java.util.*;

class Solution {
    public void flatten(TreeNode root) {
        List<TreeNode> nodes = new ArrayList<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        if (root != null) stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            nodes.add(node);
            if (node.right != null) stack.push(node.right);
            if (node.left != null) stack.push(node.left);
        }
        for (int i = 0; i + 1 < nodes.size(); i++) {
            TreeNode current = nodes.get(i);
            TreeNode following = nodes.get(i + 1);
            current.left = null;
            current.right = following;
        }
        if (!nodes.isEmpty()) {
            TreeNode last = nodes.get(nodes.size() - 1);
            last.left = null;
            last.right = null;
        }
    }
}
