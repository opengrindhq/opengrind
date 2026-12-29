class Solution {
    public TreeNode constructCompleteTree(int[] values) {
        int n = values.length;
        TreeNode[] nodes = new TreeNode[n];
        for (int i = 0; i < n; i++) nodes[i] = new TreeNode(values[i]);
        for (int i = 0; i < n; i++) {
            int left = 2 * i + 1;  // position i's children, when those positions exist
            int right = 2 * i + 2;
            if (left < n) nodes[i].left = nodes[left];
            if (right < n) nodes[i].right = nodes[right];
        }
        return nodes[0];
    }
}
