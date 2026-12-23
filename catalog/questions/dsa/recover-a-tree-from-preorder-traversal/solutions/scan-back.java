class Solution {
    public TreeNode recoverFromPreorder(String traversal) {
        // Read every node first as {depth, value}, in the order they were written.
        List<int[]> entries = new ArrayList<>();
        int i = 0;
        while (i < traversal.length()) {
            int depth = 0;
            while (traversal.charAt(i) == '-') {
                depth++;
                i++;
            }
            int value = 0;
            while (i < traversal.length() && Character.isDigit(traversal.charAt(i))) {
                value = value * 10 + (traversal.charAt(i) - '0');
                i++;
            }
            entries.add(new int[] {depth, value});
        }

        List<TreeNode> nodes = new ArrayList<>();
        for (int[] entry : entries) {
            nodes.add(new TreeNode(entry[1]));
        }
        // Node 0 is the root. Every later node hangs from an earlier one.
        for (int k = 1; k < entries.size(); k++) {
            int depth = entries.get(k)[0];
            // The parent is the nearest earlier node exactly one level up.
            int j = k - 1;
            while (entries.get(j)[0] != depth - 1) {
                j--;
            }
            TreeNode node = nodes.get(k);
            TreeNode parent = nodes.get(j);
            if (parent.left == null) {
                parent.left = node;
            } else {
                parent.right = node;
            }
        }
        return nodes.get(0);
    }
}
