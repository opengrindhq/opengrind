class Solution {
    private List<Integer> subtreeValues(TreeNode top) {
        List<Integer> values = new ArrayList<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(top);
        while (!stack.isEmpty()) {
            TreeNode current = stack.pop();
            values.add(current.val);
            if (current.left != null) stack.push(current.left);
            if (current.right != null) stack.push(current.right);
        }
        return values;
    }

    public int[] findFrequentTreeSum(TreeNode root) {
        Map<Integer, Integer> counts = new HashMap<>();
        Deque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            List<Integer> walked = subtreeValues(node); // the whole subtree, read again for every node above it too
            int total = 0;
            for (int value : walked) total += value;
            int count = counts.getOrDefault(total, 0) + 1;
            counts.put(total, count);
            if (node.left != null) stack.push(node.left);
            if (node.right != null) stack.push(node.right);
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
