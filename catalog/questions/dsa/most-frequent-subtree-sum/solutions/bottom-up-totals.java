class Solution {
    public int[] findFrequentTreeSum(TreeNode root) {
        List<TreeNode> order = new ArrayList<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            order.add(node);
            if (node.left != null) stack.push(node.left);
            if (node.right != null) stack.push(node.right);
        }
        Map<TreeNode, Integer> totalOf = new HashMap<>();
        Map<Integer, Integer> counts = new HashMap<>();
        for (int i = order.size() - 1; i >= 0; i--) {
            TreeNode node = order.get(i);
            int left = node.left != null ? totalOf.get(node.left) : 0;
            int right = node.right != null ? totalOf.get(node.right) : 0;
            int total = node.val + left + right;
            totalOf.put(node, total);
            int count = counts.getOrDefault(total, 0) + 1;
            counts.put(total, count);
        }
        int best = 0;
        for (int c : counts.values()) best = Math.max(best, c);
        List<Integer> result = new ArrayList<>();
        for (Map.Entry<Integer, Integer> entry : counts.entrySet()) {
            if (entry.getValue() == best) result.add(entry.getKey());
        }
        int[] out = new int[result.size()];
        for (int i = 0; i < out.length; i++) out[i] = result.get(i);
        return out;
    }
}
