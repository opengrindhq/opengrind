class Solution {
    public List<Integer> findMode(TreeNode root) {
        Map<Integer, Integer> counts = new HashMap<>();
        Stack<TreeNode> stack = new Stack<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            if (node == null) {
                continue;
            }
            int value = node.val;
            int count = counts.getOrDefault(value, 0) + 1;
            counts.put(value, count);
            stack.push(node.left);
            stack.push(node.right);
        }
        int best = Collections.max(counts.values());
        List<Integer> modes = new ArrayList<>();
        for (Map.Entry<Integer, Integer> entry : counts.entrySet()) {
            if (entry.getValue() == best) {
                modes.add(entry.getKey());
            }
        }
        return modes;
    }
}
