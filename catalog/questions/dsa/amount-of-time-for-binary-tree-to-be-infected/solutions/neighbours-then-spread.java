class Solution {
    public int amountOfTime(TreeNode root, int start) {
        // Link every node to its parent and its children, in both directions.
        HashMap<Integer, List<Integer>> neighbours = new HashMap<>();
        ArrayDeque<TreeNode> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            TreeNode node = stack.pop();
            neighbours.putIfAbsent(node.val, new ArrayList<>());
            for (TreeNode child : new TreeNode[] {node.left, node.right}) {
                if (child != null) {
                    neighbours.get(node.val).add(child.val);
                    neighbours.computeIfAbsent(child.val, k -> new ArrayList<>()).add(node.val);
                    stack.push(child);
                }
            }
        }

        // Spread from the start, in the order nodes fall ill. The latest minute is the answer.
        HashMap<Integer, Integer> dist = new HashMap<>();
        ArrayDeque<Integer> queue = new ArrayDeque<>();
        dist.put(start, 0);
        queue.add(start);
        int best = 0;
        while (!queue.isEmpty()) {
            int v = queue.poll();
            int minute = dist.get(v);
            int later = minute + 1;  // when the healthy neighbours of v fall ill
            List<Integer> near = neighbours.getOrDefault(v, new ArrayList<>());
            for (int w : near) {
                if (!dist.containsKey(w)) {
                    dist.put(w, later);
                    best = Math.max(best, later);
                    queue.add(w);
                }
            }
        }
        return best;
    }
}
