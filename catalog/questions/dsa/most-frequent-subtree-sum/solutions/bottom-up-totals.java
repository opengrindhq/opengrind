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
            int total = node.val;
            if (node.left != null) total += totalOf.get(node.left);
            if (node.right != null) total += totalOf.get(node.right);
            totalOf.put(node, total);
            counts.merge(total, 1, Integer::sum);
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
