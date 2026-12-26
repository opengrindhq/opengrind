class Solution {
    public int[] treeQueries(TreeNode root, int[] queries) {
        int[] answers = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int q = queries[i];
            // Start over for every query: walk the tree, skipping the removed subtree.
            int deepest = 0;
            Deque<TreeNode> stack = new ArrayDeque<>();
            Deque<Integer> depths = new ArrayDeque<>();
            stack.push(root);
            depths.push(0);
            while (!stack.isEmpty()) {
                TreeNode node = stack.pop();
                int d = depths.pop();
                if (node.val == q) continue;
                deepest = Math.max(deepest, d);
                for (TreeNode child : new TreeNode[] {node.left, node.right}) {
                    if (child != null) {
                        stack.push(child);
                        depths.push(d + 1);
                    }
                }
            }
            answers[i] = deepest;
        }
        return answers;
    }
}
