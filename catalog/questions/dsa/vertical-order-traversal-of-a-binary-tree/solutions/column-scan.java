class Solution {
    public List<List<Integer>> verticalTraversal(TreeNode root) {
        List<int[]> nodes = new ArrayList<>();
        collect(root, 0, 0, nodes);
        int leftmost = 0;
        int rightmost = 0;
        for (int[] node : nodes) {
            leftmost = Math.min(leftmost, node[0]);
            rightmost = Math.max(rightmost, node[0]);
        }
        List<List<Integer>> result = new ArrayList<>();
        if (nodes.isEmpty()) {
            return result;
        }
        for (int column = leftmost; column <= rightmost; column++) {
            List<int[]> found = new ArrayList<>();
            for (int[] node : nodes) {
                if (node[0] == column) {
                    found.add(new int[] {node[1], node[2]});
                }
            }
            found.sort(Comparator.<int[]>comparingInt(r -> r[0]).thenComparingInt(r -> r[1]));
            List<Integer> values = new ArrayList<>();
            for (int[] entry : found) {
                values.add(entry[1]);
            }
            result.add(values);
        }
        return result;
    }

    private void collect(TreeNode node, int col, int row, List<int[]> nodes) {
        if (node == null) {
            return;
        }
        nodes.add(new int[] {col, row, node.val});
        collect(node.left, col - 1, row + 1, nodes);
        collect(node.right, col + 1, row + 1, nodes);
    }
}
