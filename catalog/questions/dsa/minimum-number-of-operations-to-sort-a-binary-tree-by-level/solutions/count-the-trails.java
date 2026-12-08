class Solution {
    public int minimumOperations(TreeNode root) {
        int total = 0;
        List<TreeNode> level = new ArrayList<>();
        level.add(root);
        while (!level.isEmpty()) {
            int[] values = new int[level.size()];
            List<TreeNode> next = new ArrayList<>();
            for (int i = 0; i < values.length; i++) {
                TreeNode node = level.get(i);
                values[i] = node.val;
                if (node.left != null) next.add(node.left);
                if (node.right != null) next.add(node.right);
            }
            total += swapsForLevel(values);
            level = next;
        }
        return total;
    }

    // rank[j] is the position holding the value that belongs at position j.
    private int swapsForLevel(int[] values) {
        int m = values.length;
        Integer[] rank = new Integer[m];
        for (int i = 0; i < m; i++) rank[i] = i;
        Arrays.sort(rank, (a, b) -> Integer.compare(values[a], values[b]));
        boolean[] seen = new boolean[m];
        int swaps = 0;
        for (int start = 0; start < m; start++) {
            int length = 0;
            int i = start;
            while (!seen[i]) {
                seen[i] = true;
                i = rank[i];
                length++;
            }
            if (length > 0) swaps += length - 1;
        }
        return swaps;
    }
}
