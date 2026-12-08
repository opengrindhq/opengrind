class Solution {
    public int amountOfTime(TreeNode root, int start) {
        // Link every node to its parent and its children, in both directions.
        HashMap<Integer, List<Integer>> adj = new HashMap<>();
        ArrayDeque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            adj.putIfAbsent(node.val, new ArrayList<>());
            for (TreeNode child : new TreeNode[] {node.left, node.right}) {
                if (child != null) {
                    adj.get(node.val).add(child.val);
                    adj.computeIfAbsent(child.val, k -> new ArrayList<>()).add(node.val);
                    stack.push(child);
                }
            }
        }

        // Spread from the start one ring at a time. The last ring reached is the answer.
        HashMap<Integer, Integer> dist = new HashMap<>();
        ArrayDeque<Integer> queue = new ArrayDeque<>();
        dist.put(start, 0);
        queue.add(start);
        int best = 0;
        while (!queue.isEmpty()) {
            int v = queue.poll();
            for (int w : adj.getOrDefault(v, new ArrayList<>())) {
                if (!dist.containsKey(w)) {
                    dist.put(w, dist.get(v) + 1);
                    best = Math.max(best, dist.get(w));
                    queue.add(w);
                }
            }
        }
        return best;
    }
}
