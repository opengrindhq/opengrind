class Solution {
    public int widthOfBinaryTree(TreeNode root) {
        long best = 0;
        List<TreeNode> nodes = new ArrayList<>();
        List<Long> positions = new ArrayList<>();
        nodes.add(root);
        positions.add(0L);
        while (!nodes.isEmpty()) {
            long first = positions.get(0);
            long last = positions.get(positions.size() - 1);
            long width = last - first + 1;
            best = Math.max(best, width);
            List<TreeNode> nextNodes = new ArrayList<>();
            List<Long> nextPositions = new ArrayList<>();
            for (int i = 0; i < nodes.size(); i++) {
                TreeNode node = nodes.get(i);
                long rel = 2 * (positions.get(i) - first);
                if (node.left != null) {
                    nextNodes.add(node.left);
                    nextPositions.add(rel);
                }
                if (node.right != null) {
                    nextNodes.add(node.right);
                    nextPositions.add(rel + 1);
                }
            }
            nodes = nextNodes;
            positions = nextPositions;
        }
        return (int) best;
    }
}
