class Solution {
    public int maxProduct(TreeNode root) {
        // Breadth-first order: every parent comes before its children.
        List<TreeNode> nodes = new ArrayList<>();
        List<Integer> parent = new ArrayList<>();
        nodes.add(root);
        parent.add(-1);
        for (int i = 0; i < nodes.size(); i++) {
            TreeNode node = nodes.get(i);
            if (node.left != null) {
                nodes.add(node.left);
                parent.add(i);
            }
            if (node.right != null) {
                nodes.add(node.right);
                parent.add(i);
            }
        }
        // Going backwards, each node's piece is complete before it is added into its parent's.
        long[] sums = new long[nodes.size()];
        for (int j = 0; j < nodes.size(); j++) sums[j] = nodes.get(j).val;
        for (int j = nodes.size() - 1; j > 0; j--) {
            long done = sums[j];
            sums[parent.get(j)] += done;
        }
        long total = sums[0];
        // Every node but the root has an edge above it to cut.
        long best = 0;
        for (int cut = 1; cut < nodes.size(); cut++) {
            long piece = sums[cut];
            long rest = total - piece;
            long product = piece * rest;
            best = Math.max(best, product);
        }
        return (int) (best % 1000000007L);
    }
}
