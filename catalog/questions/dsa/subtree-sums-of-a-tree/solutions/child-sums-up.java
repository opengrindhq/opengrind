class Solution {
    public int[] subtreeSums(TreeNode root) {
        if (root == null) return new int[0];
        List<TreeNode> nodes = new ArrayList<>();
        List<Integer> parents = new ArrayList<>();
        nodes.add(root);
        parents.add(-1);
        for (int i = 0; i < nodes.size(); i++) {
            TreeNode node = nodes.get(i);
            if (node.left != null) {
                nodes.add(node.left);
                parents.add(i);
            }
            if (node.right != null) {
                nodes.add(node.right);
                parents.add(i);
            }
        }
        int[] sums = new int[nodes.size()];
        for (int i = 0; i < nodes.size(); i++) sums[i] = nodes.get(i).val;
        for (int i = nodes.size() - 1; i > 0; i--) {
            int parent = parents.get(i);
            sums[parent] += sums[i];
        }
        return sums;
    }
}
