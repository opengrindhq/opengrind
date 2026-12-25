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
            int own = targets.contains(node.val) ? 1 : 0;
            int left = node.left != null ? count.get(node.left.val) : 0;
            int right = node.right != null ? count.get(node.right.val) : 0;
            int total = own + left + right;
            count.put(node.val, total);
            if (!found && total == targets.size()) {
                found = true;
                answer = node.val;
            }
        }
        return answer;
    }
}
