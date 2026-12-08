class Solution {
    public int[] topView(TreeNode root) {
        TreeMap<Integer, Integer> seen = new TreeMap<>(); // column -> value of the first node met there
        ArrayDeque<TreeNode> nodes = new ArrayDeque<>();
        ArrayDeque<Integer> cols = new ArrayDeque<>();
        nodes.add(root);
        cols.add(0);
        while (!nodes.isEmpty()) {
            TreeNode node = nodes.poll();
            int col = cols.poll();
            seen.putIfAbsent(col, node.val);
            if (node.left != null) {
                nodes.add(node.left);
                cols.add(col - 1);
            }
            if (node.right != null) {
                nodes.add(node.right);
                cols.add(col + 1);
            }
        }
        int[] result = new int[seen.size()];
        int i = 0;
        for (int v : seen.values()) result[i++] = v;
        return result;
    }
}
