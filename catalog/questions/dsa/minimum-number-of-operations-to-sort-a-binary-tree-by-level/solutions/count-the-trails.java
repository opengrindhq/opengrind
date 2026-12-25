class Solution {
    public int minimumOperations(TreeNode root) {
        int total = 0;
        List<TreeNode> below = new ArrayList<>();
        below.add(root);
        while (!below.isEmpty()) {
            List<TreeNode> level = below;
            below = new ArrayList<>();
            int m = level.size();
            int[] values = new int[m];
            for (int i = 0; i < m; i++) {
                TreeNode node = level.get(i);
                values[i] = node.val;
                if (node.left != null) below.add(node.left);
                if (node.right != null) below.add(node.right);
            }
            // The value position i needs sits at position arrows[i].
            Integer[] arrows = new Integer[m];
            for (int i = 0; i < m; i++) arrows[i] = i;
            Arrays.sort(arrows, (a, b) -> Integer.compare(values[a], values[b]));
            boolean[] seen = new boolean[m];
            for (int start = 0; start < m; start++) {
                int length = 0;
                int i = start;
                while (!seen[i]) {
                    seen[i] = true;
                    i = arrows[i];
                    length++;
                }
                int swaps = Math.max(length - 1, 0); // a loop already counted has length 0 here
                total += swaps;
            }
        }
        return total;
    }
}
