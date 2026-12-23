import java.util.*;

class Solution {
    public void recoverTree(TreeNode root) {
        List<TreeNode> nodes = new ArrayList<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            nodes.add(node);
            if (node.left != null) stack.push(node.left);
            if (node.right != null) stack.push(node.right);
        }

        for (int i = 0; i < nodes.size(); i++) {
            for (int j = i + 1; j < nodes.size(); j++) {
                TreeNode a = nodes.get(i);
                TreeNode b = nodes.get(j);
                swapValues(a, b);
                List<Integer> values = readInOrder(root);
                List<Integer> falls = new ArrayList<>();
                for (int k = 1; k < values.size(); k++) {
                    if (values.get(k - 1) >= values.get(k)) falls.add(k);
                }
                if (falls.isEmpty()) return;
                swapValues(a, b);
            }
        }
    }

    private void swapValues(TreeNode a, TreeNode b) {
        int held = a.val;
        a.val = b.val;
        b.val = held;
    }

    private List<Integer> readInOrder(TreeNode top) {
        List<Integer> read = new ArrayList<>();
        Deque<TreeNode> pending = new ArrayDeque<>();
        TreeNode node = top;
        while (!pending.isEmpty() || node != null) {
            while (node != null) {
                pending.push(node);
                node = node.left;
            }
            node = pending.pop();
            read.add(node.val);
            node = node.right;
        }
        return read;
    }
}
