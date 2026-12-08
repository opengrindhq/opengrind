class Solution {
    public int largestTreeRoot(int[] parent) {
        int n = parent.length;
        int[] root = new int[n];
        Arrays.fill(root, -1);
        for (int start = 0; start < n; start++) {
            int x = start;
            while (root[x] == -1 && parent[x] != -1) x = parent[x];
            if (root[x] == -1) root[x] = x;
            int r = root[x];
            int y = start;
            while (root[y] == -1) {
                root[y] = r;
                y = parent[y];
            }
        }
        int[] treeSize = new int[n];
        for (int x = 0; x < n; x++) treeSize[root[x]]++;
        int best = -1;
        for (int x = 0; x < n; x++) {
            if (parent[x] == -1 && (best == -1 || treeSize[x] > treeSize[best])) best = x;
        }
        return best;
    }
}
