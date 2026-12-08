class Solution {
    public TreeNode buildTree(int[] parent) {
        int n = parent.length;
        TreeNode[] nodes = new TreeNode[n];
        List<List<Integer>> kids = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            nodes[i] = new TreeNode(i);
            kids.add(new ArrayList<>());
        }
        int root = 0;
        for (int i = 0; i < n; i++) {
            if (parent[i] == -1) root = i;
            else kids.get(parent[i]).add(i);
        }
        for (int p = 0; p < n; p++) {
            List<Integer> c = kids.get(p);
            if (c.size() > 0) nodes[p].left = nodes[c.get(0)];
            if (c.size() > 1) nodes[p].right = nodes[c.get(1)];
        }
        return nodes[root];
    }
}
