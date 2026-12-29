import java.util.*;

class Solution {
    public TreeNode constructCompleteTree(int[] values) {
        TreeNode root = new TreeNode(values[0]);
        for (int k = 1; k < values.length; k++) {
            TreeNode child = new TreeNode(values[k]);
            // Read the tree level by level until a node has room.
            Deque<TreeNode> queue = new ArrayDeque<>();
            queue.add(root);
            while (!queue.isEmpty()) {
                TreeNode node = queue.remove();
                if (node.left == null) {
                    node.left = child;
                    break;
                }
                if (node.right == null) {
                    node.right = child;
                    break;
                }
                queue.add(node.left);
                queue.add(node.right);
            }
        }
        return root;
    }
}
