class Solution {
    public int[] largestValues(TreeNode root) {
        List<Integer> result = new ArrayList<>();
        List<TreeNode> row = new ArrayList<>();
        if (root != null) row.add(root);
        while (!row.isEmpty()) {
            // Start from a value in this row, not from 0: every value may be negative.
            int best = row.get(0).val;
            List<TreeNode> nextRow = new ArrayList<>();
            for (TreeNode node : row) {
                best = Math.max(best, node.val);
                if (node.left != null) nextRow.add(node.left);
                if (node.right != null) nextRow.add(node.right);
            }
            result.add(best);
            row = nextRow;
        }
        int[] out = new int[result.size()];
        for (int i = 0; i < out.length; i++) {
            out[i] = result.get(i);
        }
        return out;
    }
}
