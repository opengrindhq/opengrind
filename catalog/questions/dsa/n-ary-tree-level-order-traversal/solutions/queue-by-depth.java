class Solution {
    public List<List<Integer>> levelOrder(Node root) {
        List<List<Integer>> levels = new ArrayList<>();
        if (root == null) return levels;
        Deque<Node> pending = new ArrayDeque<>();
        pending.add(root);
        while (!pending.isEmpty()) {
            // Count first: every node waiting now is at the same depth.
            int size = pending.size();
            List<Integer> level = new ArrayList<>();
            for (int i = 0; i < size; i++) {
                Node node = pending.poll();
                level.add(node.val);
                pending.addAll(node.children);
            }
            levels.add(level);
        }
        return levels;
    }
}
