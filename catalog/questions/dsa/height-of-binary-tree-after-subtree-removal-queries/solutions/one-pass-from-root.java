class Solution {
    public int[] treeQueries(TreeNode root, int[] queries) {
        // Parents come before children in this order.
        List<TreeNode> order = new ArrayList<>();
        Map<TreeNode, Integer> depth = new HashMap<>();
        Map<TreeNode, Integer> height = new HashMap<>();
        Map<TreeNode, Integer> best = new HashMap<>();
        Map<Integer, TreeNode> byValue = new HashMap<>();
        Deque<TreeNode> queue = new ArrayDeque<>();
        depth.put(root, 0);
        queue.add(root);
        while (!queue.isEmpty()) {
            TreeNode node = queue.poll();
            order.add(node);
            byValue.put(node.val, node);
            for (TreeNode child : new TreeNode[] {node.left, node.right}) {
                if (child != null) {
                    depth.put(child, depth.get(node) + 1);
                    queue.add(child);
                }
            }
        }
        for (int i = order.size() - 1; i >= 0; i--) {
            TreeNode node = order.get(i);
            int h = 0;
            for (TreeNode child : new TreeNode[] {node.left, node.right})
                if (child != null) h = Math.max(h, height.get(child) + 1);
            height.put(node, h);
        }
        best.put(root, -1);
        for (TreeNode node : order) {
            for (int side = 0; side < 2; side++) {
                TreeNode child = side == 0 ? node.left : node.right;
                TreeNode other = side == 0 ? node.right : node.left;
                if (child == null) continue;
                int via = depth.get(node);
                if (other != null) via = Math.max(via, depth.get(node) + 1 + height.get(other));
                best.put(child, Math.max(best.get(node), via));
            }
        }
        int[] answer = new int[queries.length];
        for (int i = 0; i < queries.length; i++) answer[i] = best.get(byValue.get(queries[i]));
        return answer;
    }
}
