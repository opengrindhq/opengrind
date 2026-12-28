class Solution {
    public int[] findSubtreeSizes(int[] parent, String s) {
        int n = parent.length;
        // Find each node's new parent by climbing its original ancestors.
        int[] newParent = new int[n];
        Arrays.fill(newParent, -1);
        for (int x = 1; x < n; x++) {
            int y = parent[x];
            while (y != -1 && s.charAt(y) != s.charAt(x)) y = parent[y];
            newParent[x] = y != -1 ? y : parent[x];
        }

        // Every node adds one to itself and to each of its final ancestors.
        int[] size = new int[n];
        for (int v = 0; v < n; v++) {
            int u = v;
            while (u != -1) {
                size[u]++;
                u = newParent[u];
            }
        }
        return size;
    }
}
