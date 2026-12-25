import java.util.*;

class Solution {
    public List<Integer> lowestCommonAncestor(TreeNode root, int p, int q) {
        // One pass records each node's parent. Values are distinct, so a value identifies its node.
        Map<Integer, Integer> parent = new HashMap<>();
        Set<Integer> present = new HashSet<>();
        present.add(root.val);
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            for (TreeNode child : new TreeNode[]{node.left, node.right}) {
                if (child != null) {
                    parent.put(child.val, node.val);
                    present.add(child.val);
                    stack.push(child);
                }
            }
        }
        if (!present.contains(p) || !present.contains(q)) return new ArrayList<>();

        // Collect p and each of its ancestors, then climb from q until we reach that set.
        Set<Integer> ancestors = new HashSet<>();
        ancestors.add(p);
        int above = p;
        while (parent.containsKey(above)) {
            above = parent.get(above);
            ancestors.add(above);
        }
        int candidate = q;
        while (!ancestors.contains(candidate)) candidate = parent.get(candidate);
        List<Integer> result = new ArrayList<>();
        result.add(candidate);
        return result;
    }
}
