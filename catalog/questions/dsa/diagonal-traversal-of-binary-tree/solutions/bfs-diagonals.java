class Solution {
    public int[] diagonalTraversal(TreeNode root) {
        if (root == null) return new int[0];
        TreeMap<Integer, List<Integer>> buckets = new TreeMap<>();
        Deque<TreeNode> nodes = new ArrayDeque<>();
        Deque<Integer> diagonals = new ArrayDeque<>();
        nodes.add(root);
        diagonals.add(0);
        while (!nodes.isEmpty()) {
            TreeNode node = nodes.poll();
            int diagonal = diagonals.poll();
            buckets.computeIfAbsent(diagonal, k -> new ArrayList<>()).add(node.val);
            if (node.left != null) {
                nodes.add(node.left);
                diagonals.add(diagonal + 1);
            }
            if (node.right != null) {
                nodes.add(node.right);
                diagonals.add(diagonal);
            }
        }
        List<Integer> flat = new ArrayList<>();
        for (List<Integer> bucket : buckets.values()) flat.addAll(bucket);
        int[] result = new int[flat.size()];
        for (int i = 0; i < result.length; i++) result[i] = flat.get(i);
        return result;
    }
}
