class Solution {
    public int pathSum(TreeNode root, int targetSum) {
        // counts holds how many times each running total occurs above the current node. The 0 is the total above the root.
        Map<Long, Integer> counts = new HashMap<>();
        counts.put(0L, 1);
        return visit(root, 0L, targetSum, counts);
    }

    private int visit(TreeNode node, long above, long targetSum, Map<Long, Integer> counts) {
        if (node == null) {
            return 0;
        }
        long total = above + node.val;
        long need = total - targetSum; // a path ending here matches if the total above its start is this
        int hits = counts.getOrDefault(need, 0);
        int found = hits;
        counts.put(total, counts.getOrDefault(total, 0) + 1);
        found += visit(node.left, total, targetSum, counts);
        found += visit(node.right, total, targetSum, counts);
        counts.put(total, counts.get(total) - 1); // no node still to come is below this one
        return found;
    }
}
