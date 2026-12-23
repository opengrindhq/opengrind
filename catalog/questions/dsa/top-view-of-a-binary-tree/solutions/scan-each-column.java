class Solution {
    public int[] topView(TreeNode root) {
        List<int[]> order = new ArrayList<>(); // {column, value} in level order
        ArrayDeque<TreeNode> nodes = new ArrayDeque<>();
        ArrayDeque<Integer> cols = new ArrayDeque<>();
        nodes.add(root);
        cols.add(0);
        int low = 0, high = 0;
        while (!nodes.isEmpty()) {
            TreeNode node = nodes.poll();
            int col = cols.poll();
            order.add(new int[] {col, node.val});
            low = Math.min(low, col);
            high = Math.max(high, col);
            if (node.left != null) {
                nodes.add(node.left);
                cols.add(col - 1);
            }
            if (node.right != null) {
                nodes.add(node.right);
                cols.add(col + 1);
            }
        }
        int[] result = new int[high - low + 1];
        for (int c = low; c <= high; c++) {
            // place counts the entries passed over before the first one in column c.
            for (int place = 0; place < order.size(); place++) {
                if (order.get(place)[0] == c) {
                    result[c - low] = order.get(place)[1];
                    break;
                }
            }
        }
        return result;
    }
}
