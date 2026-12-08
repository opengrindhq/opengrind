class Solution {
    public int pathSum(TreeNode root, int targetSum) {
        Map<Long, Integer> counts = new HashMap<>();
        counts.put(0L, 1);
        return countBelow(root, 0L, targetSum, counts);
    }

    private int countBelow(TreeNode node, long above, long target, Map<Long, Integer> counts) {
        if (node == null) {
            return 0;
        }
        long total = above + node.val;
        int found = counts.getOrDefault(total - target, 0);
        counts.merge(total, 1, Integer::sum);
        found += countBelow(node.left, total, target, counts);
        found += countBelow(node.right, total, target, counts);
        counts.merge(total, -1, Integer::sum);
        return found;
    }
}
