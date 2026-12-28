class Solution {
    public TreeNode buildTree(int[] parent) {
        int n = parent.length;
        TreeNode[] nodes = new TreeNode[n];
        for (int i = 0; i < n; i++) nodes[i] = new TreeNode(i);
        int root = 0;
        for (int p = 0; p < n; p++) {
            if (parent[p] == -1) root = p;
            List<Integer> kids = new ArrayList<>();
            for (int i = 0; i < n; i++) {  // read the whole list to find who names p
                if (parent[i] == p) kids.add(i);
            }
            if (kids.size() > 0) nodes[p].left = nodes[kids.get(0)];
            if (kids.size() > 1) nodes[p].right = nodes[kids.get(1)];
        }
        return nodes[root];
    }
}
