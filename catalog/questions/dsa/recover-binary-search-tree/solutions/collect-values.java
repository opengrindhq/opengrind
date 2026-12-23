import java.util.*;

class Solution {
    public void recoverTree(TreeNode root) {
        List<TreeNode> nodes = new ArrayList<>();
        List<Integer> values = new ArrayList<>();
        Deque<TreeNode> pending = new ArrayDeque<>();
        TreeNode node = root;
        while (!pending.isEmpty() || node != null) {
            while (node != null) {
                pending.push(node);
                node = node.left;
            }
            node = pending.pop();
            nodes.add(node);
            values.add(node.val);
            node = node.right;
        }

        TreeNode first = null;
        TreeNode second = null;
        for (int k = 0; k + 1 < nodes.size(); k++) {
            int earlier = values.get(k);
            int later = values.get(k + 1);
            if (earlier > later) {
                if (first == null) first = nodes.get(k);
                second = nodes.get(k + 1);
            }
        }
        int swapped = first.val;
        first.val = second.val;
        second.val = swapped;
    }
}
