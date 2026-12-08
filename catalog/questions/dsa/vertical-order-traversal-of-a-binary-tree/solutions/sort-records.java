class Solution {
    public List<List<Integer>> verticalTraversal(TreeNode root) {
        List<int[]> records = new ArrayList<>();
        collect(root, 0, 0, records);
        records.sort(Comparator.<int[]>comparingInt(r -> r[0]).thenComparingInt(r -> r[1]).thenComparingInt(r -> r[2]));
        List<List<Integer>> result = new ArrayList<>();
        int current = 0;
        for (int[] record : records) {
            if (result.isEmpty() || record[0] != current) {
                result.add(new ArrayList<>());
                current = record[0];
            }
            result.get(result.size() - 1).add(record[2]);
        }
        return result;
    }

    private void collect(TreeNode node, int col, int row, List<int[]> records) {
        if (node == null) {
            return;
        }
        records.add(new int[] {col, row, node.val});
        collect(node.left, col - 1, row + 1, records);
        collect(node.right, col + 1, row + 1, records);
    }
}
