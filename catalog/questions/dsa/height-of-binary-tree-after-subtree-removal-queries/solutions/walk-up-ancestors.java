class Solution {
    public int[] treeQueries(TreeNode root, int[] queries) {
        List<TreeNode> order = new ArrayList<>();
        Map<TreeNode, TreeNode> parent = new HashMap<>();
        Map<TreeNode, Integer> depth = new HashMap<>();
        Map<TreeNode, Integer> height = new HashMap<>();
        Map<Integer, TreeNode> byValue = new HashMap<>();
        Deque<TreeNode> queue = new ArrayDeque<>();
        parent.put(root, null);
        depth.put(root, 0);
        queue.add(root);
        while (!queue.isEmpty()) {
            TreeNode node = queue.poll();
            order.add(node);
            byValue.put(node.val, node);
            for (TreeNode child : new TreeNode[] {node.left, node.right}) {
                if (child != null) {
                    parent.put(child, node);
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
        int[] answers = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            // Walk from the removed node up to the root, taking the best branch at each ancestor.
            TreeNode child = byValue.get(queries[i]);
            TreeNode x = parent.get(child);
            int best = -1;
            while (x != null) {
                TreeNode other = x.left == child ? x.right : x.left;
                int d = depth.get(x);
                int h = other != null ? height.get(other) : -1; // no other side: only x itself is left
                int via = d + 1 + h;
                best = Math.max(best, via);
                child = x;
                x = parent.get(x);
            }
            answers[i] = best;
        }
        return answers;
    }
}
