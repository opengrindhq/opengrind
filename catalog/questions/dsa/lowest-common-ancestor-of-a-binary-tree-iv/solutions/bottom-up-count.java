class Solution {
    public int lowestCommonAncestor(TreeNode root, int[] nodes) {
        Set<Integer> targets = new HashSet<>();
        for (int v : nodes) {
            targets.add(v);
        }
        List<TreeNode> order = new ArrayList<>();
        order.add(root);
        for (int i = 0; i < order.size(); i++) {
            TreeNode node = order.get(i);
            if (node.left != null) order.add(node.left);
            if (node.right != null) order.add(node.right);
        }
        Map<Integer, Integer> count = new HashMap<>();
        boolean found = false;
        int answer = 0;
        for (int i = order.size() - 1; i >= 0; i--) {
            TreeNode node = order.get(i);
            int total = targets.contains(node.val) ? 1 : 0;
            if (node.left != null) total += count.get(node.left.val);
            if (node.right != null) total += count.get(node.right.val);
            count.put(node.val, total);
            if (!found && total == targets.size()) {
                found = true;
                answer = node.val;
            }
        }
        return answer;
    }
}
